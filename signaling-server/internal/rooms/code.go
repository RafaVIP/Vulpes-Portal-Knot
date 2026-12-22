// Package rooms implementa el generador de códigos de sala y el almacén
// en memoria del servidor de señalización de Vulpes portal: knot.
package rooms

import (
	"crypto/rand"
	"fmt"
	"strings"
)

const (
	// codeAlphabet excluye los caracteres visuales ambiguos (0, O, 1, I).
	// Su longitud es 32 (potencia de dos), lo que permite mapear cada byte
	// aleatorio a un índice sin sesgo usando una máscara de bits.
	codeAlphabet = "23456789ABCDEFGHJKLMNPQRSTUVWXYZ"

	// codeLength es la longitud fija de todo código de sala.
	codeLength = 6

	// codeAlphabetMask = len(codeAlphabet) - 1 = 31. Como la longitud del
	// alfabeto es una potencia de dos, la máscara evita el sesgo del módulo.
	codeAlphabetMask = len(codeAlphabet) - 1
)

// NewCode genera un código de sala aleatorio y criptográficamente seguro de
// codeLength caracteres tomado de codeAlphabet mediante crypto/rand.
//
// La reintentación ante colisiones (códigos ya en uso) la hace el Store,
// que es quien posee el estado de unicidad de los códigos.
func NewCode() (string, error) {
	buf := make([]byte, codeLength)
	if _, err := rand.Read(buf); err != nil {
		return "", fmt.Errorf("rooms: leer crypto/rand: %w", err)
	}

	out := make([]byte, codeLength)
	for i, b := range buf {
		out[i] = codeAlphabet[int(b)&codeAlphabetMask]
	}
	return string(out), nil
}

// NormalizeCode aplica la normalización del contrato HTTP:
// strings.ToUpper(strings.TrimSpace(code)).
func NormalizeCode(code string) string {
	return strings.ToUpper(strings.TrimSpace(code))
}

// IsValidCode reporta si code está normalizado y cumple el formato canónico:
// codeLength caracteres, todos dentro de codeAlphabet.
func IsValidCode(code string) bool {
	if len(code) != codeLength {
		return false
	}
	for _, r := range code {
		if !strings.ContainsRune(codeAlphabet, r) {
			return false
		}
	}
	return true
}
