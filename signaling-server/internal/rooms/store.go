package rooms

import (
	"encoding/json"
	"errors"
	"fmt"
	"sync"
	"time"
)

// Errores del almacén. internal/httpapi los mapea a códigos HTTP:
// ErrNotFound→404, ErrCapacityExceeded→429, ErrInvalidPayload y
// ErrInvalidRole→400, ErrNotSaved→409.
var (
	ErrNotFound         = errors.New("rooms: sala no encontrada")
	ErrCapacityExceeded = errors.New("rooms: cupo de jugadores simultáneos lleno")
	ErrInvalidRole      = errors.New("rooms: rol desconocido (esperado host o guest)")
	ErrInvalidPayload   = errors.New("rooms: payload obligatorio vacío")
	ErrNotSaved         = errors.New("rooms: la sala no está en estado saved")
	ErrCodeExhausted    = errors.New("rooms: agotaron los reintentos para generar un código único")
)

// Status es el estado de ciclo de vida de una sala (readme §3).
type Status string

const (
	StatusActive Status = "active" // partida en curso, ocupa cupo
	StatusSaved  Status = "saved"  // partida guardada, libre de cupo
)

// Role identifica quién envía candidatos ICE en el trickle (readme §4).
type Role string

const (
	RoleHost  Role = "host"
	RoleGuest Role = "guest"
)

// SDP es una descripción de sesión WebRTC (offer o answer) con formato
// tipado según el contrato HTTP del readme §4.
type SDP struct {
	Type string // "offer" o "answer"
	SDP  string // texto SDP
}

// ICECandidate es un candidato ICE trickle; se conserva el campo
// canónico "candidate".
type ICECandidate struct {
	Candidate string
}

// SaveBlob es el snapshot opaco del estado de la partida: lo produce el
// juego del host y el servidor lo devuelve íntegro al reanudar.
type SaveBlob json.RawMessage

// Room es el estado tipado de una sala en el almacén.
type Room struct {
	Code      string
	Status    Status
	CreatedAt time.Time
	UpdatedAt time.Time
	Offer     *SDP // offer original del host (se conserva tras resume)
	HostICE   []ICECandidate
	Answer    *SDP // answer del invitado (se limpia tras resume)
	GuestICE  []ICECandidate
	Save      SaveBlob
}

// createCodeRetries es el límite de reintentos ante colisión de código.
// Con 6 posiciones del alfabeto de 32 símbolos el espacio es 32^6, así
// que en la práctica casi nunca se llega a este límite.
const createCodeRetries = 32

// Store es el almacén en memoria de salas (readme §6.3): un
// map[string]*Room protegido por sync.RWMutex. Cada sala es un par de
// jugadores, así que el cupo de maxPlayers se traduce a maxPlayers/2
// salas activas simultáneas. El almacén nunca borra salas por TTL: el
// spec exige que el save/resume sea no destructivo.
type Store struct {
	mu             sync.RWMutex
	rooms          map[string]*Room
	maxPlayers     int
	maxActiveRooms int
}

// NewStore crea un almacén con el tope de jugadores simultáneos del
// .env (MAX_PLAYERS, default 10). maxPlayers debe ser positivo.
func NewStore(maxPlayers int) (*Store, error) {
	if maxPlayers <= 0 {
		return nil, fmt.Errorf("rooms: maxPlayers inválido: %d", maxPlayers)
	}
	return &Store{
		rooms:          make(map[string]*Room),
		maxPlayers:     maxPlayers,
		maxActiveRooms: maxPlayers / 2,
	}, nil
}

// Create crea una sala en estado active con la oferta del host y sus
// candidatos ICE iniciales. Rechaza con ErrCapacityExceeded si todas las
// salas de cupo están ocupadas y reintenta ante colisión de código.
func (s *Store) Create(offer SDP, hostICE []ICECandidate) (Room, error) {
	if offer.SDP == "" && offer.Type == "" {
		return Room{}, ErrInvalidPayload
	}
	now := time.Now()
	s.mu.Lock()
	defer s.mu.Unlock()

	if s.activeRoomCount() >= s.maxActiveRooms {
		return Room{}, ErrCapacityExceeded
	}

	for attempt := 0; attempt < createCodeRetries; attempt++ {
		code, err := NewCode()
		if err != nil {
			return Room{}, err
		}
		if _, exists := s.rooms[code]; !exists {
			room := &Room{
				Code:      code,
				Status:    StatusActive,
				CreatedAt: now,
				UpdatedAt: now,
				Offer:     &offer,
				HostICE:   cloneICE(hostICE),
			}
			s.rooms[code] = room
			return room.clone(), nil
		}
	}
	return Room{}, ErrCodeExhausted
}

// Get devuelve una copia snapshot de la sala. La copia evita que el
// handler serialice datos a medio escribir por otras goroutines.
func (s *Store) Get(code string) (Room, error) {
	code = NormalizeCode(code)
	s.mu.RLock()
	defer s.mu.RUnlock()
	room, ok := s.rooms[code]
	if !ok {
		return Room{}, ErrNotFound
	}
	return room.clone(), nil
}

// AppendICE anexa candidatos trickle al host o al guest y devuelve el
// total de candidatos de ese rol tras el anexado (lo que responde el
// endpoint POST /rooms/{code}/ice).
func (s *Store) AppendICE(code string, role Role, candidates []ICECandidate) (int, error) {
	code = NormalizeCode(code)
	switch role {
	case RoleHost, RoleGuest:
	default:
		return 0, ErrInvalidRole
	}
	s.mu.Lock()
	defer s.mu.Unlock()
	room, ok := s.rooms[code]
	if !ok {
		return 0, ErrNotFound
	}
	switch role {
	case RoleHost:
		room.HostICE = append(room.HostICE, cloneICE(candidates)...)
	case RoleGuest:
		room.GuestICE = append(room.GuestICE, cloneICE(candidates)...)
	}
	room.UpdatedAt = time.Now()
	if role == RoleHost {
		return len(room.HostICE), nil
	}
	return len(room.GuestICE), nil
}

// SetAnswer guarda la answer del invitado y sus candidatos ICE. Reemplaza
// el ICE previo del guest porque una nueva answer implica renegociación.
func (s *Store) SetAnswer(code string, answer SDP, guestICE []ICECandidate) error {
	code = NormalizeCode(code)
	if answer.SDP == "" && answer.Type == "" {
		return ErrInvalidPayload
	}
	s.mu.Lock()
	defer s.mu.Unlock()
	room, ok := s.rooms[code]
	if !ok {
		return ErrNotFound
	}
	a := answer
	room.Answer = &a
	room.GuestICE = cloneICE(guestICE)
	room.UpdatedAt = time.Now()
	return nil
}

// Save guarda el snapshot de la partida y pasa la sala a estado saved,
// liberando su cupo. Re-guardar sobre una sala ya saved sobreescribe el
// snapshot (permitido: el host puede volver a guardar).
func (s *Store) Save(code string, blob SaveBlob) error {
	code = NormalizeCode(code)
	if len(blob) == 0 {
		return ErrInvalidPayload
	}
	s.mu.Lock()
	defer s.mu.Unlock()
	room, ok := s.rooms[code]
	if !ok {
		return ErrNotFound
	}
	room.Save = append(SaveBlob(nil), blob...)
	room.Status = StatusSaved
	room.UpdatedAt = time.Now()
	return nil
}

// Resume reabre una sala saved en estado active y devuelve el snapshot
// que el cliente necesita para continuar. Limpia la negociación vieja
// (answer e ICE de ambos lados) y conserva el offer y el save: el host
// renegocia WebRTC y el snapshot es el estado valioso de la partida, que
// el spec indica conservar (sin borrado destructivo por TTL).
func (s *Store) Resume(code string) (Room, error) {
	code = NormalizeCode(code)
	s.mu.Lock()
	defer s.mu.Unlock()
	room, ok := s.rooms[code]
	if !ok {
		return Room{}, ErrNotFound
	}
	if room.Status != StatusSaved {
		return Room{}, ErrNotSaved
	}
	room.Answer = nil
	room.HostICE = nil
	room.GuestICE = nil
	room.Status = StatusActive
	room.UpdatedAt = time.Now()
	return room.clone(), nil
}

// Delete elimina la sala de forma definitiva (endpoint DELETE
// /rooms/{code}) y libera su cupo.
func (s *Store) Delete(code string) error {
	code = NormalizeCode(code)
	s.mu.Lock()
	defer s.mu.Unlock()
	if _, ok := s.rooms[code]; !ok {
		return ErrNotFound
	}
	delete(s.rooms, code)
	return nil
}

// Capacity reporta la ocupación actual: salas activas y su máximo
// permitido (maxPlayers/2). Útil para /healthz y observabilidad.
func (s *Store) Capacity() (activeRooms, maxRooms int) {
	s.mu.RLock()
	defer s.mu.RUnlock()
	return s.activeRoomCount(), s.maxActiveRooms
}

// activeRoomCount cuenta las salas en estado active. Debe llamarse con
// el mutex ya tomado.
func (s *Store) activeRoomCount() int {
	n := 0
	for _, room := range s.rooms {
		if room.Status == StatusActive {
			n++
		}
	}
	return n
}

// cloneICE copia un slice de candidatos para que el snapshot devuelto no
// comparta backing array con el estado interno.
func cloneICE(in []ICECandidate) []ICECandidate {
	out := make([]ICECandidate, len(in))
	copy(out, in)
	return out
}

// clone devuelve una copia independiente de la sala para leerla sin
// exponer los datos internos al llamador.
func (r *Room) clone() Room {
	out := *r
	if r.Offer != nil {
		sdp := *r.Offer
		out.Offer = &sdp
	}
	if r.Answer != nil {
		sdp := *r.Answer
		out.Answer = &sdp
	}
	out.HostICE = cloneICE(r.HostICE)
	out.GuestICE = cloneICE(r.GuestICE)
	if r.Save != nil {
		out.Save = append(SaveBlob(nil), r.Save...)
	}
	return out
}
