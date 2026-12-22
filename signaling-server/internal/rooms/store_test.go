package rooms

import (
	"errors"
	"strings"
	"sync"
	"testing"
)

func testStore(t *testing.T, maxPlayers int) *Store {
	t.Helper()
	s, err := NewStore(maxPlayers)
	if err != nil {
		t.Fatalf("NewStore(%d): %v", maxPlayers, err)
	}
	return s
}

func sampleOffer() SDP {
	return SDP{Type: "offer", SDP: "v=0\r\no=- 4611732921421936456 2 IN IP4 127.0.0.1\r\n"}
}

func sampleAnswer() SDP {
	return SDP{Type: "answer", SDP: "v=0\r\no=- 1 1 IN IP4 127.0.0.1\r\n"}
}

func TestNewStoreInvalid(t *testing.T) {
	if _, err := NewStore(0); err == nil {
		t.Error("NewStore(0) debería fallar")
	}
	if _, err := NewStore(-3); err == nil {
		t.Error("NewStore(-3) debería fallar")
	}
}

func TestCreateAndRead(t *testing.T) {
	s := testStore(t, 10)
	room, err := s.Create(sampleOffer(), []ICECandidate{
		{Candidate: "candidate:1 1 udp 2113937151 192.168.1.5 54456 typ host"},
	})
	if err != nil {
		t.Fatalf("Create: %v", err)
	}
	if !IsValidCode(room.Code) {
		t.Errorf("código inválido: %q", room.Code)
	}
	if room.Status != StatusActive {
		t.Errorf("estado inicial: got %q want %q", room.Status, StatusActive)
	}
	if room.Offer == nil || room.Offer.SDP == "" {
		t.Error("la sala debería conservar la offer del host")
	}
	if len(room.HostICE) != 1 {
		t.Errorf("ICE inicial: got %d want 1", len(room.HostICE))
	}

	got, err := s.Get(room.Code)
	if err != nil {
		t.Fatalf("Get: %v", err)
	}
	if got.Code != room.Code || got.Status != StatusActive || len(got.HostICE) != 1 {
		t.Errorf("Get devolvió una sala distinta: %+v", got)
	}

	// Normalización: minúsculas y espacios alrededor del código.
	lower := strings.ToLower(room.Code)
	got2, err := s.Get("  " + lower + " ")
	if err != nil || got2.Code != room.Code {
		t.Errorf("Get con código normalizable: got %q, err %v", got2.Code, err)
	}
}

func TestCreateCapacity(t *testing.T) {
	s := testStore(t, 10) // 5 salas activas (2 jugadores por sala)
	var codes []string
	for i := 0; i < 5; i++ {
		r, err := s.Create(sampleOffer(), nil)
		if err != nil {
			t.Fatalf("creación %d: %v", i, err)
		}
		codes = append(codes, r.Code)
	}
	rooms, max := s.Capacity()
	if rooms != 5 || max != 5 {
		t.Errorf("Capacity: got (%d,%d) want (5,5)", rooms, max)
	}
	if _, err := s.Create(sampleOffer(), nil); !errors.Is(err, ErrCapacityExceeded) {
		t.Errorf("salas extra: got err %v, se esperaba ErrCapacityExceeded", err)
	}

	// Guardar una sala libera su cupo y permite una nueva creación.
	if err := s.Save(codes[0], SaveBlob(`{"estado":"mitad"}`)); err != nil {
		t.Fatalf("Save: %v", err)
	}
	if _, err := s.Create(sampleOffer(), nil); err != nil {
		t.Errorf("tras salvar una sala debería haber cupo: %v", err)
	}
}

func TestCreateUniqueCodes(t *testing.T) {
	s := testStore(t, 10)
	seen := make(map[string]bool)
	for i := 0; i < 5; i++ {
		r, err := s.Create(sampleOffer(), nil)
		if err != nil {
			t.Fatalf("Create %d: %v", i, err)
		}
		if !IsValidCode(r.Code) || seen[r.Code] {
			t.Fatalf("código duplicado o inválido: %q", r.Code)
		}
		seen[r.Code] = true
	}
}

func TestAppendICE(t *testing.T) {
	s := testStore(t, 10)
	r, err := s.Create(sampleOffer(), nil)
	if err != nil {
		t.Fatalf("Create: %v", err)
	}

	n, err := s.AppendICE(r.Code, RoleHost, []ICECandidate{
		{Candidate: "candidate:1 1 udp 1 host"},
		{Candidate: "candidate:2 1 udp 2 host"},
	})
	if err != nil || n != 2 {
		t.Errorf("AppendICE host: got (%d, %v), se esperaba (2, nil)", n, err)
	}

	n, err = s.AppendICE(r.Code, RoleGuest, []ICECandidate{
		{Candidate: "candidate:3 1 udp 1 guest"},
	})
	if err != nil || n != 1 {
		t.Errorf("AppendICE guest: got (%d, %v), se esperaba (1, nil)", n, err)
	}

	if _, err := s.AppendICE(r.Code, Role("admin"), nil); !errors.Is(err, ErrInvalidRole) {
		t.Errorf("rol inválido: got err %v, se esperaba ErrInvalidRole", err)
	}
	if _, err := s.AppendICE("XXXXXX", RoleHost, nil); !errors.Is(err, ErrNotFound) {
		t.Errorf("sala inexistente: got err %v, se esperaba ErrNotFound", err)
	}

	got, err := s.Get(r.Code)
	if err != nil {
		t.Fatalf("Get: %v", err)
	}
	if len(got.HostICE) != 2 || len(got.GuestICE) != 1 {
		t.Errorf("ICE tras append: host=%d guest=%d", len(got.HostICE), len(got.GuestICE))
	}
}

func TestSetAnswer(t *testing.T) {
	s := testStore(t, 10)
	r, err := s.Create(sampleOffer(), nil)
	if err != nil {
		t.Fatalf("Create: %v", err)
	}

	if err := s.SetAnswer(r.Code, sampleAnswer(), []ICECandidate{
		{Candidate: "candidate:4 1 udp 1 guest"},
	}); err != nil {
		t.Fatalf("SetAnswer: %v", err)
	}
	got, err := s.Get(r.Code)
	if err != nil {
		t.Fatalf("Get: %v", err)
	}
	if got.Answer == nil || got.Answer.Type != "answer" {
		t.Error("la answer no se guardó")
	}
	if len(got.GuestICE) != 1 {
		t.Error("el ICE del guest no se guardó")
	}

	// Una segunda answer reemplaza el ICE previo (renegociación).
	if err := s.SetAnswer(r.Code, sampleAnswer(), []ICECandidate{
		{Candidate: "candidate:5 1 udp 1 guest"},
		{Candidate: "candidate:6 1 udp 2 guest"},
	}); err != nil {
		t.Fatalf("segunda SetAnswer: %v", err)
	}
	got2, err := s.Get(r.Code)
	if err != nil {
		t.Fatalf("Get: %v", err)
	}
	if len(got2.GuestICE) != 2 {
		t.Errorf("guest ICE tras reemplazo: got %d, se esperaba 2", len(got2.GuestICE))
	}

	if err := s.SetAnswer(r.Code, SDP{}, nil); !errors.Is(err, ErrInvalidPayload) {
		t.Errorf("answer vacía: got err %v, se esperaba ErrInvalidPayload", err)
	}
	if err := s.SetAnswer("YYYYYY", sampleAnswer(), nil); !errors.Is(err, ErrNotFound) {
		t.Errorf("sala inexistente: got err %v, se esperaba ErrNotFound", err)
	}
}

func TestSaveResume(t *testing.T) {
	s := testStore(t, 10)
	r, err := s.Create(sampleOffer(), []ICECandidate{
		{Candidate: "candidate:host1"},
	})
	if err != nil {
		t.Fatalf("Create: %v", err)
	}
	if err := s.SetAnswer(r.Code, sampleAnswer(), []ICECandidate{
		{Candidate: "candidate:guest1"},
	}); err != nil {
		t.Fatalf("SetAnswer: %v", err)
	}
	if _, err := s.AppendICE(r.Code, RoleHost, []ICECandidate{
		{Candidate: "candidate:host2"},
	}); err != nil {
		t.Fatalf("AppendICE: %v", err)
	}

	blob := SaveBlob(`{"partida":{"ronda":3}}`)
	if err := s.Save(r.Code, blob); err != nil {
		t.Fatalf("Save: %v", err)
	}

	saved, err := s.Get(r.Code)
	if err != nil {
		t.Fatalf("Get tras save: %v", err)
	}
	if saved.Status != StatusSaved {
		t.Errorf("estado tras save: got %q, se esperaba %q", saved.Status, StatusSaved)
	}
	if string(saved.Save) != string(blob) {
		t.Errorf("save no conservado: %q", saved.Save)
	}

	// Resume: reabre en active, limpia la negociación vieja y conserva
	// el offer y el save.
	resumed, err := s.Resume(r.Code)
	if err != nil {
		t.Fatalf("Resume: %v", err)
	}
	if resumed.Status != StatusActive {
		t.Errorf("estado tras resume: got %q", resumed.Status)
	}
	if resumed.Answer != nil || len(resumed.GuestICE) != 0 || len(resumed.HostICE) != 0 {
		t.Errorf("resume no limpió la negociación vieja: %+v", resumed)
	}
	if resumed.Offer == nil {
		t.Error("resume debió conservar la offer del host")
	}
	if string(resumed.Save) != string(blob) {
		t.Errorf("resume debió devolver el save intacto: %q", resumed.Save)
	}

	// Re-resume sobre una sala active es un error de estado.
	if _, err := s.Resume(r.Code); !errors.Is(err, ErrNotSaved) {
		t.Errorf("re-resume: got err %v, se esperaba ErrNotSaved", err)
	}
	if _, err := s.Resume("ZZZZZZ"); !errors.Is(err, ErrNotFound) {
		t.Errorf("resume de sala inexistente: got err %v, se esperaba ErrNotFound", err)
	}
}

func TestDelete(t *testing.T) {
	s := testStore(t, 10)
	r, err := s.Create(sampleOffer(), nil)
	if err != nil {
		t.Fatalf("Create: %v", err)
	}

	if err := s.Delete(r.Code); err != nil {
		t.Fatalf("Delete: %v", err)
	}
	if _, err := s.Get(r.Code); !errors.Is(err, ErrNotFound) {
		t.Errorf("Get tras delete: got err %v, se esperaba ErrNotFound", err)
	}
	if err := s.Delete(r.Code); !errors.Is(err, ErrNotFound) {
		t.Errorf("re-delete: got err %v, se esperaba ErrNotFound", err)
	}
	// El cupo queda liberado.
	if _, err := s.Create(sampleOffer(), nil); err != nil {
		t.Errorf("tras delete debería haber cupo: %v", err)
	}
}

func TestGetIsSnapshot(t *testing.T) {
	s := testStore(t, 10)
	r, err := s.Create(sampleOffer(), []ICECandidate{
		{Candidate: "candidate:1"},
	})
	if err != nil {
		t.Fatalf("Create: %v", err)
	}
	first, err := s.Get(r.Code)
	if err != nil {
		t.Fatalf("Get: %v", err)
	}

	// Una mutación posterior no debe afectar la copia devuelta antes.
	if _, err := s.AppendICE(r.Code, RoleHost, []ICECandidate{
		{Candidate: "candidate:2"},
	}); err != nil {
		t.Fatalf("AppendICE: %v", err)
	}
	second, err := s.Get(r.Code)
	if err != nil {
		t.Fatalf("Get: %v", err)
	}
	if len(first.HostICE) != 1 {
		t.Errorf("el snapshot viejo fue mutado: len %d", len(first.HostICE))
	}
	if len(second.HostICE) != 2 {
		t.Errorf("el snapshot nuevo está incompleto: len %d", len(second.HostICE))
	}
}

func TestConcurrentAppend(t *testing.T) {
	s := testStore(t, 10)
	r, err := s.Create(sampleOffer(), nil)
	if err != nil {
		t.Fatalf("Create: %v", err)
	}

	const goroutines = 8
	const perGoroutine = 10
	var wg sync.WaitGroup
	for i := 0; i < goroutines; i++ {
		wg.Add(1)
		go func() {
			defer wg.Done()
			for j := 0; j < perGoroutine; j++ {
				if _, err := s.AppendICE(r.Code, RoleHost, []ICECandidate{
					{Candidate: "candidate:x"},
				}); err != nil {
					t.Errorf("AppendICE concurrente: %v", err)
					return
				}
			}
		}()
	}
	wg.Wait()

	got, err := s.Get(r.Code)
	if err != nil {
		t.Fatalf("Get: %v", err)
	}
	if len(got.HostICE) != goroutines*perGoroutine {
		t.Errorf("candidatos perdidos: len %d, se esperaba %d", len(got.HostICE), goroutines*perGoroutine)
	}
}
