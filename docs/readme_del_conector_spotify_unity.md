# Conector Spotify para Vulpes — Comunicación con Unity y widget

> Idea 01 del libro [[Ideas para IA]]. Requisitos:
> 1. Widget en la esquina: 🎵 "Escuchando ahora: *canción — artista*" + icono.
> 2. **La música debe sonar dentro del juego** (audio del navegador, no del Spotify de escritorio).

## 1. Arquitectura

```
┌─────────────────────────────── Navegador ───────────────────────────────┐
│                                                                          │
│  Página WebGL del juego (index.html)                                     │
│  ┌────────────────────────┐    jslib (plugins .jslib de Unity)           │
│  │ Spotify SDK (JS)       │◄────────────────────────────► Unity (WASM)  │
│  │ Web Playback SDK       │   comandos: play/pause/next/volume           │
│  │ reproduce audio real   │   eventos: track changed, state, position    │
│  └───────────┬────────────┘                                               │
└──────────────┼───────────────────────────────────────────────────────────┘
               │ OAuth (token) — el puente local lo gestiona
               ▼
┌─────────────────────────────── Puente local ─────────────────────────────┐
│ spotify-bridge.py (ya prototipado en scripts/)                           │
│  • Sirve el flujo OAuth y guarda el token                                 │
│  • Expone /token, /now-playing (MPRIS) como fallback                      │
│  • Lee Spotify del sistema para el widget cuando el SDK no está activo    │
└───────────────────────────────────────────────────────────────────────────┘
```

**Por qué esta arquitectura:**
- Unity WebGL **no puede** usar MPRIS/D-Bus ni APIs nativas: todo audio y red pasa por el navegador.
- El **Web Playback SDK** de Spotify es la única forma de reproducir música de Spotify *dentro* de la página del juego (requiere cuenta **Premium** y un token OAuth válido).
- El puente local (Python) ya existe y resuelve el OAuth y el fallback de solo lectura.

## 2. Lado JS: Spotify SDK dentro de la página WebGL

Unity WebGL permite inyectar JS mediante **`.jslib`** (plugins de la build). Crear
`unity-project/Assets/Plugins/WebGL/SpotifyBridge.jslib`:

```javascript
mergeInto(LibraryManager.library, {
  // Estado global del SDK en la página
  _spotify: null,

  // Inicializa el Web Playback SDK con un token y devuelve device ID
  Spotify_Init: function (tokenPtr) {
    var token = UTF8ToString(tokenPtr);
    var player = new Spotify.Player({
      name: 'Vulpes',
      getOAuthToken: function (cb) { cb(token); },
      volume: 0.8
    });
    player.connect();
    player.addListener('player_state_changed', function (state) {
      if (!state) return;
      var track = state.track_window.current_track;
      // Evento a Unity: OnSpotifyStateChanged con JSON
      var json = JSON.stringify({
        playing: !state.paused,
        title: track.name,
        artist: track.artists.map(function (a) { return a.name; }).join(', '),
        album: track.album.name,
        durationMs: track.duration_ms,
        positionMs: state.position,
        uri: track.uri
      });
      SendMessage('OnSpotifyStateChanged', json);
    });
    _spotify = player;
  },

  Spotify_Play: function () { _spotify && _spotify.resume(); },
  Spotify_Pause: function () { _spotify && _spotify.pause(); },
  Spotify_Next: function () { _spotify && _spotify.skipToNext(); },
  Spotify_Prev: function () { _spotify && _spotify.previousTrack(); },
  Spotify_SetVolume: function (v) { _spotify && _spotify.setVolume(v); },
  Spotify_Transfer: function (uriPtr) {
    // Reproducir una URI concreta (ej. playlist del juego)
    _spotify && _spotify.transferMyState(UriToString(uriPtr), true, true);
  }
});
```

Notas:
- `SendMessage('OnSpotifyStateChanged', json)` llega a un método `void OnSpotifyStateChanged(string json)` en un MonoBehaviour de Unity.
- El SDK se carga en el HTML: `<script src="https://sdk.scdn.co/spotify-player.js"></script>` (añadir a la página de la build o usar `unity-project`'s builder page).
- **Política de autoplay del navegador**: la reproducción solo puede empezar tras un gesto del usuario (clic en "Reproducir música" o similar). El widget debe tener ese botón.

## 3. Lado Unity: widget y controlador

### 3.1 `SpotifyConnector.cs` (MonoBehaviour)

```csharp
using System;
using UnityEngine;

public class SpotifyConnector : MonoBehaviour
{
    public string WidgetText;      // referencias UI del widget
    public GameObject IconNode;    // icono 🎵 / gris
    const string BridgeUrl = "http://127.0.0.1:8765";

    // Llamado por el jslib cuando el SDK cambia de estado
    void OnSpotifyStateChanged(string json)
    {
        // Parsear y actualizar el widget (ver 3.2)
    }

    // Fallback: si el SDK no está activo, consultar el puente (solo lectura)
    IEnumerator PollFallback()
    {
        while (true) {
            yield return new WaitForSeconds(5f);
            using (var www = UnityWebRequest.Get(BridgeUrl + "/now-playing")) {
                yield return www.SendWebRequest();
                if (www.result == UnityWebRequest.Result.Success)
                    ParseAndShow(www.downloadHandler.text);
                else
                    HideWidget();   // sin música / puente apagado
            }
        }
    }

    // Comandos hacia la página (declarados con [DllImport("__Internal")])
    [DllImport("__Internal")] static extern void Spotify_Init(string token);
    [DllImport("__Internal")] static extern void Spotify_Play();
    [DllImport("__Internal")] static extern void Spotify_Pause();
    [DllImport("__Internal")] static extern void Spotify_Next();
    [DllImport("__Internal")] static extern void Spotify_SetVolume(float v);
}
```

### 3.2 Widget (UI)

Panel anclado **esquina inferior izquierda**, con dos estados:

**Estado A — hay música sonando:**
- Icono: 🎵 verde (`HudIcons.svg` del repo tiene iconos HUD reutilizables).
- Texto: `Escuchando ahora: {title} — {artist}`.
- Botones: ⏮ ⏯ ⏭ + volumen, y **icono de música 🎵 junto al de pausa** que al pulsarlo
  **abre el menú de Spotify** (lista de la canción actual, álbum, artista, etc.;
  en WebGL se abre como panel in-game alimentado por el puente, o como último
  recurso `open` de la URI en el Spotify de escritorio).

**Estado B — nada sonando (mini lista colapsable):**
- El widget colapsado muestra solo el icono 🎵 gris con texto "Sin música".
- Al pulsarlo se **expande una mini lista colapsable** con canciones disponibles
  (viene del puente: `GET /tracks`, ver §3.4): título — artista, máx. ~8 visibles
  con scroll, cada una con botón ▶.
- Al elegir una canción: con Premium/SDK → `Spotify_Transfer(uri)` y suena en el
  juego; sin SDK → se abre en el Spotify del sistema y el widget pasa a Estado A
  por polling del puente.
- La lista se pliega automáticamente al empezar a sonar o tras N segundos sin interacción.

### 3.3 Obtención del token OAuth (✅ implementado en el puente)

El puente (`spotify-bridge.py`) ya incluye el flujo Authorization Code + PKCE:
1. **Requisito** (una sola vez): una app de Spotify en developer.spotify.com/dashboard con
   redirect URI `http://127.0.0.1:8765/callback`. Guarda el ID en
   `~/.config/spotify-bridge/config` (`SPOTIFY_CLIENT_ID=...`) y usa el
   lanzador automatizado: `scripts/spotify-bridge.sh` (inicia el puente y abre
   el navegador en `/auth` solo la primera vez; luego el token se refresca solo).
   También se puede lanzar a mano con `--client-id ID`.
2. `GET /auth` → el puente genera state + code challenge (S256) y redirige al
   navegador a la página de autorización de Spotify.
3. El usuario autoriza; Spotify redirige a `GET /callback?code=...&state=...`;
   el puente intercambia el code por el token y lo guarda en
   `~/.config/spotify-bridge/token.json` (con refresh token y **refresh
   automático** cuando expira).
4. El juego consulta `GET /token` (`{"hasToken": true/false}`) y, si hay token,
   lo lee del archivo vía el propio puente y llama a `Spotify_Init(token)`.

⚠️ El Web Playback SDK requiere **Premium**. Sin Premium, el conector degrada a modo
"visual": el widget muestra la canción (puente MPRIS ya funcional) pero la música
suena en el Spotify del sistema, no dentro del juego.

### 3.4 Login para otros jugadores ("solo el login normal")

Los pasos del punto 1 de §3.3 (crear la app, configurar el client_id) los hace el
desarrollador **una sola vez** y el client_id es público: queda configurado en el
puente y puede incluirse en el juego. Otro jugador **no** repite esos pasos:

1. Abre el juego (con el puente corriendo: en esta máquina arranca solo vía el
   servicio systemd de usuario `spotify-bridge.service`, activado con
   `systemctl --user enable --now`).
2. El juego consulta `/token`; si responde `hasToken:false`, muestra un botón
   "Iniciar sesión con Spotify" que abre `http://127.0.0.1:8765/auth` en el navegador.
3. El jugador inicia sesión y autoriza en la página de Spotify (login normal).
4. El puente guarda el token con refresh automático → el juego ya tiene todo lo
   necesario y no vuelve a pedir nada.

Para distribuir el juego a terceros, se incluye el puente + lanzador
(`scripts/spotify-bridge.sh`) en el paquete; el jugador solo ejecuta el lanzador
y hace el login.

### 3.5 Endpoint `/tracks` del puente (lista para el estado sin música)

El puente se extiende con `GET http://127.0.0.1:8765/tracks`:
- Con token OAuth válido: canciones de una playlist preferida o guardadas
  (`/v1/playlists/{id}/tracks` o `/v1/me/tracks`, paginadas, limit ~20).
- Sin token: lista vacía `{"tracks": []}` y el widget muestra "Sin música" sin lista.
- Cada entrada: `{uri, title, artist, album, artUrl}` — la `uri` es la que usa
  `Spotify_Transfer` para reproducirla.

## 4. Protocolo de mensajes (resumen)

| Dirección | Mensaje | Contenido |
|-----------|---------|-----------|
| Unity → JS | `Spotify_Init(token)` | inicializa el SDK |
| Unity → JS | `Spotify_Play/Pause/Next/Prev/SetVolume` | control de reproducción |
| JS → Unity | `OnSpotifyStateChanged(json)` | `{playing,title,artist,album,durationMs,positionMs,uri}` |
| Unity → puente | `GET /token` | access token OAuth |
| Unity → puente | `GET /now-playing` | fallback solo lectura (ya implementado) |
| Unity → puente | `GET /tracks` | lista de canciones para la mini lista colapsable |

## 5. Pasos de implementación

1. ✅ Puente MPRIS prototipado (`scripts/spotify-bridge.py`, probado en vivo).
2. ✅ Extender el puente: endpoints `/token` + flujo OAuth (`/auth`, `/callback`,
   refresh automático). Lanzador automatizado `scripts/spotify-bridge.sh` y
   servicio systemd de usuario activado. Falta solo el client_id real de una app.
3. Crear `SpotifyBridge.jslib` y la página con el SDK de Spotify.
4. `SpotifyConnector.cs` + widget de esquina en la escena.
5. Probar: gesto del usuario → "Reproducir" → música suena en el juego y el widget se actualiza.
6. Commit + documentación en `docs/`.
