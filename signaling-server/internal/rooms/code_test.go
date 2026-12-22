package rooms

import "testing"

func TestNewCode(t *testing.T) {
	unicos := make(map[string]struct{})
	const muestras = 2000

	for i := 0; i < muestras; i++ {
		code, err := NewCode()
		if err != nil {
			t.Fatalf("NewCode() devolvió error: %v", err)
		}
		if len(code) != codeLength {
			t.Fatalf("código con longitud incorrecta: %q", code)
		}
		if !IsValidCode(code) {
			t.Fatalf("código generado no pasa IsValidCode: %q", code)
		}
		unicos[code] = struct{}{}
	}

	// Con 32^6 ≈ 1.07e9 códigos posibles, 2000 muestras deberían ser casi
	// todas únicas; esto detecta un generador degenerado.
	if len(unicos) < muestras-5 {
		t.Errorf("esperaba ~%d códigos únicos, obtuve %d", muestras, len(unicos))
	}
}

func TestNormalizeCode(t *testing.T) {
	casos := []struct {
		entrada string
		salida  string
	}{
		{" k7m4px ", "K7M4PX"},
		{"K7M4PX", "K7M4PX"},
		{"", ""},
		{"  \t ", ""},
	}
	for _, c := range casos {
		if got := NormalizeCode(c.entrada); got != c.salida {
			t.Errorf("NormalizeCode(%q) = %q, se esperaba %q", c.entrada, got, c.salida)
		}
	}
}

func TestIsValidCode(t *testing.T) {
	casos := []struct {
		entrada string
		valido  bool
	}{
		{"K7M4PX", true},
		{"234567", true},
		{"234569", true},
		{"k7m4px", false},  // minúsculas: no son el formato canónico
		{"K7M4P", false},   // longitud corta
		{"K7M4PXY", false}, // longitud larga
		{"K0M4PX", false},  // '0' fuera del alfabeto
		{"K1M4PX", false},  // '1' fuera del alfabeto
		{"OI5XK9", false},  // 'O' e 'I' fuera del alfabeto
		{"", false},        // vacío
	}
	for _, c := range casos {
		if got := IsValidCode(c.entrada); got != c.valido {
			t.Errorf("IsValidCode(%q) = %v, se esperaba %v", c.entrada, got, c.valido)
		}
	}
}
