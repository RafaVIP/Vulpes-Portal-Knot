# README — Servidor de Señalización (Vulpes portal: knot)

Especificación arquitectónica y guía de implementación del **servidor de señalización en Go** para **Vulpes portal: knot** (sin modificar la lógica ni el código del juego en Unity). Su función es coordinar el *handshake* WebRTC (`offer`, `answer` y trickle ICE) mediante códigos cortos persistibles/reanudables para partidas de 2 jugadores, permitiendo que el tráfico en tiempo real viaje directo por `RTCDataChannel` P2P a costo \$0 de operación.

## 1. Alcance, límites y decisiones cerradas

### Dentro del alcance

* API HTTP de salas en Go (`<= 10` jugadores simultáneos / hasta 5 pares).
* Códigos cortos de 6 caracteres sin ambiguos (`crypto/rand`), **reutilizables para guardar y continuar partida** (el código no expira por TTL agresivo al cerrar sesión; pasa a `saved` y puede reabrirse en `active`).
* Relectura del `offer` en el lobby y soporte de **trickle ICE** (`POST /rooms/{code}/ice`) para minimizar el tiempo de conexión.
* Almacenamiento en memoria con `sync.RWMutex` usando **structs tipados**.
* Logs estructurados en JSON por línea orientados a depuración por IA.

### Fuera del alcance (en esta etapa)

* Física, simulación, *netcode* de Unity, `.jslib` o UI del juego.
* Seguridad estricta (tokens de rol/autorización, anti-fuerza bruta o firmas).
* Servidores TURN propios o de pago (se asume P2P con STUN gratuito en costo \$0).
* Preparación/migración a producción web (se pospone explícitamente).

## 2. Estructura del repositorio y ubicación del servidor

```text
Vulpes portal: knot/
├── README.md
├── .gitignore
├── .env.example
├── docs/
│   ├── architecture.md
│   ├── signaling-contract.md
│   └── migration-plan.md
├── signaling-server/
│   ├── go.mod
│   ├── go.sum
│   ├── cmd/
│   │   └── server/
│   │       └── main.go
│   ├── internal/
│   │   ├── rooms/
│   │   │   ├── store.go
│   │   │   └── code.go
│   │   └── httpapi/
│   │       ├── handlers.go
│   │       └── cors.go
│   └── test-harness/
│       └── index.html
├── unity-project/
│   ├── Assets/
│   │   ├── Plugins/
│   │   │   └── WebGL/
│   │   │       └── WebRtcBridge.jslib
│   │   └── Scripts/
│   │       └── Networking/
│   │           ├── WebRtcClient.cs
│   │           ├── NetProtocol.cs
│   │           └── LobbyController.cs
│   ├── Packages/
│   └── ProjectSettings/
├── builds/
│   └── webgl-local/
│       └── StreamingAssets/
│           └── net-config.json
├── deploy/
│   ├── worker/
│   │   └── signaling-worker/
│   └── webgl-hosting/
└── scripts/
    ├── run-local-signaling.sh
    └── serve-webgl-local.sh
```

## 3. Modelo de datos y ciclo de vida de sala

Estados de `Room`:

* `active`: sala abierta para *handshake* y juego en curso.
* `saved`: partida cerrada por el host con snapshot/metadatos conservados bajo el mismo `code`.

Reglas de operación:

* **Concurrencia:** tope de 10 jugadores simultáneos (rechazo simple `429`/`503` si se excede el cupo).
* **Relectura:** `GET /rooms/{code}` permite releer `offer`, ICE del host y `save` (si existe) sin quemar el código.
* **Guardar y continuar:**
  1. Al cerrar la sesión, el host envía `POST /rooms/{code}/save` con el estado/snapshot; la sala pasa a `saved` manteniendo el `code`.
  2. Al reabrir, el host llama `POST /rooms/{code}/resume`, lo que limpia `answer` e ICE previos, devuelve el `save` y vuelve la sala a `active` para renegociar WebRTC.
* **Reloj y *polling*:**
  * Evitar borrado por TTL que destruya partidas guardadas; cualquier *ticker* de mantenimiento debe ser espaciado (p. ej. 60 s solo para marcar desconexión/inactividad de presencia, nunca para borrar `saved`).
  * En el cliente (fuera del servidor), *polling* de signaling en **300–500 ms** durante el lobby y detención inmediata al abrir el `RTCDataChannel`.

## 4. Contrato HTTP del endpoint corto

| Método y ruta | Propósito | Request | Response |
| :--- | :--- | :--- | :--- |
| `POST /rooms` | Crea sala (`status: "active"`) y guarda `offer` + ICE inicial | `{ "offer": {...}, "ice": [...] }` | `201`: `{ "code": "K7M4PX", "status": "active" }` |
| `GET /rooms/{code}` | Lee `status`, `offer`, ICE del host y `save` (si existe) | — | `200`: `{ "status": ..., "offer": ..., "ice": [...], "save": ... }` |
| `POST /rooms/{code}/ice` | Anexa candidatos ICE incrementales (trickle) | `{ "role": "host"\|"guest", "ice": [...] }` | `200`: `{ "ok": true, "count": N }` |
| `POST /rooms/{code}/answer` | Guarda `answer` e ICE del invitado | `{ "answer": {...}, "ice": [...] }` | `200`: `{ "ok": true }` |
| `GET /rooms/{code}/answer` | Consulta estado de respuesta (`pending` / `ready`) | — | `200`: `{ "status": "pending"\|"ready", "answer": ..., "ice": [...] }` |
| `POST /rooms/{code}/save` | Guarda snapshot y marca sala como `saved` | `{ "save": {...} }` | `200`: `{ "code": "K7M4PX", "status": "saved" }` |
| `POST /rooms/{code}/resume` | Reabre sala en `active`, limpia SDP/ICE viejos y retorna `save` | — | `200`: `{ "code": "K7M4PX", "status": "active", "save": {...} }` |
| `DELETE /rooms/{code}` | Elimina sala explícitamente | — | `200`: `{ "ok": true }` |

Validaciones mínimas:

* Normalizar `{code}` con `strings.ToUpper(strings.TrimSpace(code))`.
* Rechazar `offer`/`answer` vacíos con `400`.
* Limitar tamaño del cuerpo con `http.MaxBytesReader` (512 KB–1 MB para acomodar *snapshots* de continuación).

## 5. Configuración (`.env.example`)

```env
SIGNALING_ADDR=:8787
ALLOWED_ORIGIN=*
MAX_PLAYERS=10
MAX_BODY_BYTES=1048576
PRESENCE_TICK_SECONDS=60
```

## 6. Implementación paso a paso en Go

1. **Módulo:** inicializar `go mod init vulpes-knot/signaling-server` dentro de `signaling-server/`.
2. **Códigos (`internal/rooms/code.go`):** generar 6 caracteres con alfabeto `23456789ABCDEFGHJKLMNPQRSTUVWXYZ` usando `crypto/rand` y reintentar ante colisión.
3. **Almacén (`internal/rooms/store.go`):** `map[string]*Room` protegido por `sync.RWMutex` con structs tipados (`Status`, `Offer`, `HostICE`, `Answer`, `GuestICE`, `SaveBlob`, `UpdatedAt`) y métodos para crear, leer, anexar ICE, guardar `answer`, `save`, `resume`, `delete` y control de cupo (≤ 10 jugadores).
4. **HTTP & CORS (`internal/httpapi/`):** `cors.go` para preflight `OPTIONS` y cabeceras; `handlers.go` con decodificación estricta, códigos de error uniformes y `MaxBytesReader`.
5. **Entrada (`cmd/server/main.go`):** carga de env, `log/slog` en JSON, registro de `/rooms`, `/rooms/` y `/healthz`, y apagado limpio con `signal.NotifyContext` + `http.Server.Shutdown`.

### Logs estructurados para depuración por IA

Emitir una línea JSON por evento con campos fijos: `ts`, `level`, `req_id`, `code`, `role`, `event` (`room_created`, `offer_read`, `ice_appended`, `answer_set`, `room_saved`, `room_resumed`, `room_deleted`, `capacity_rejected`), `status`, `latency_ms`, `ice_count`, `err`. Evitar volcar el SDP completo.

## 7. Ejecución y pruebas locales (1 máquina / LAN)

1. Arrancar el servidor:

   ```bash
   cd signaling-server
   SIGNALING_ADDR=:8787 ALLOWED_ORIGIN="*" go run ./cmd/server
   ```

2. Verificar salud y flujo básico con `curl` (`/healthz`, `POST /rooms`, `GET /rooms/{code}`, `POST /rooms/{code}/ice`, `POST /rooms/{code}/answer`, `POST /rooms/{code}/save`, `POST /rooms/{code}/resume`).
3. Validar P2P real con `signaling-server/test-harness/index.html` en dos pestañas y luego en LAN.

## 8. Test para 2 jugadores mediante Tailscale (incluye otro país)

Para probar con una segunda persona en otra red o país **sin desplegar todavía en la nube ni pagar servidores**, usa **Tailscale** (plan personal gratuito). Esto resuelve el acceso HTTP al servidor de señalización y mejora el *NAT traversal* entre ambos equipos.

### Paso 1 — Compartir tu máquina en Tailscale (Host)

1. En `admin.tailscale.com` → **Machines**, abre el menú `...` de la PC donde corre el servidor y elige **Share**.
2. Envía el enlace de invitación a la cuenta de Tailscale del segundo jugador (así solo podrá ver tu PC y no el resto de tu red).
3. Anota tu IP de Tailscale (`100.x.y.z`) con `tailscale ip -4`.

### Paso 2 — Levantar el servidor y abrir firewall

1. Arranca Go escuchando en `:8787` (todas las interfaces, incluida `tailscale0`, no solo `127.0.0.1`):

   ```bash
   cd signaling-server
   SIGNALING_ADDR=:8787 ALLOWED_ORIGIN="*" go run ./cmd/server
   ```

2. Si tienes firewall local activo en Linux (p. ej. `ufw` o `firewalld`), permite el puerto `8787/tcp` únicamente en la interfaz `tailscale0`.
3. Verifica en tu propia máquina:

   ```bash
   curl http://<TU_IP_TAILSCALE>:8787/healthz
   ```

### Paso 3 — Conectar ambos jugadores y validar P2P

1. **Jugador 2 (Invitado):** acepta el enlace de Tailscale y verifica conectividad abriendo `http://<TU_IP_TAILSCALE>:8787/healthz` en su navegador (debe responder `200 OK`).
2. **URL de señalización:** en el `test-harness/index.html` (o en la config del cliente), ambos deben apuntar `signalingBaseUrl` a `http://<TU_IP_TAILSCALE>:8787` (nunca a `localhost` desde el equipo remoto).
3. **Flujo de prueba:**
   * Host crea sala → obtiene código de 6 caracteres.
   * Invitado ingresa el código → se une y completa `answer` + ICE.
   * Confirmar en ambos lados que el `RTCDataChannel` abre y se intercambian mensajes.
   * Probar `POST /rooms/{code}/save` y `POST /rooms/{code}/resume` para verificar que el código sobrevive y reconecta.

### Notas importantes para la prueba con Tailscale

* **Evitar *mixed content*:** sirve el *test harness* o el build de Unity desde un origen `http://` local. Si el cliente se abre por `https://`, el navegador bloqueará las peticiones hacia `http://100.x.y.z:8787`.
* **Fallback de red:** sin Tailscale ni despliegue público, el servidor local no es alcanzable desde otro país. Incluso con Tailscale, si un firewall corporativo bloquea el tráfico UDP directo de WebRTC, el `RTCDataChannel` podría requerir reintento o cambio de red al no contar con TURN.