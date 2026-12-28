#!/usr/bin/env python3
"""
spotify-bridge.py — Puente local para el conector Spotify de Vulpes (Idea 01).

Lee el estado de Spotify del sistema vía MPRIS (D-Bus) y lo expone en un
endpoint HTTP local que el juego (Unity WebGL) puede consultar desde el
navegador sin cuenta Premium ni OAuth:

    GET http://127.0.0.1:8765/now-playing
    → {"playing": true, "title": "...", "artist": "...", "album": "...",
       "artUrl": "...", "trackUri": "...", "positionUs": ..., "lengthUs": ...}

    GET http://127.0.0.1:8765/tracks
    → {"tracks": [{"uri", "title", "artist", "album", "artUrl"}, ...]}
    Lista para la mini lista colapsable del widget cuando no hay nada sonando.
    Usa la Web API de Spotify si hay un token OAuth; sin token responde
    {"tracks": []}. El token se obtiene con el flujo OAuth incluido:

    GET http://127.0.0.1:8765/auth
    → Redirige a la página de autorización de Spotify (requiere client_id:
      env SPOTIFY_CLIENT_ID o --client-id; crea una app en
      developer.spotify.com/dashboard con redirect URI
      http://127.0.0.1:8765/callback).

    GET http://127.0.0.1:8765/callback
    → Spotify redirige aquí tras autorizar; el puente intercambia el code por
      un token (Authorization Code + PKCE) y lo guarda en
      ~/.config/spotify-bridge/token.json, con refresh automático.

Uso:
    python3 scripts/spotify-bridge.py [--port 8765] [--client-id ID]

Si Spotify no está corriendo o no hay pista, responde playing:false y el
juego puede ocultar el widget. Solo depende de busctl (sistema) y Python 3.
"""

import argparse
import base64
import hashlib
import json
import os
import secrets
import subprocess
import threading
import time
import urllib.error
import urllib.parse
import urllib.request
from http.server import BaseHTTPRequestHandler, ThreadingHTTPServer

TOKEN_PATH = os.path.expanduser("~/.config/spotify-bridge/token.json")
SCOPES = ("user-library-read user-read-playback-state "
          "user-modify-playback-state user-read-private")

# Se rellena en main() con --client-id o el env SPOTIFY_CLIENT_ID
CLIENT_ID = os.environ.get("SPOTIFY_CLIENT_ID", "")

PENDING_AUTH = {}  # {"state": ..., "verifier": ...} del flujo en curso


def save_token(data):
    os.makedirs(os.path.dirname(TOKEN_PATH), exist_ok=True)
    tmp = TOKEN_PATH + ".tmp"
    with open(tmp, "w") as f:
        json.dump(data, f)
    os.replace(tmp, TOKEN_PATH)


def refresh_token():
    """Refresca el access token con el refresh token (si hay client_id)."""
    if not CLIENT_ID or not os.path.exists(TOKEN_PATH):
        return None
    try:
        data = json.load(open(TOKEN_PATH))
    except (json.JSONDecodeError, OSError):
        return None
    if not data.get("refresh_token"):
        return None
    req = urllib.request.Request(
        "https://accounts.spotify.com/api/token",
        data=urllib.parse.urlencode({
            "grant_type": "refresh_token",
            "refresh_token": data["refresh_token"],
            "client_id": CLIENT_ID,
        }).encode(),
        headers={"Content-Type": "application/x-www-form-urlencoded"},
    )
    try:
        with urllib.request.urlopen(req, timeout=8) as resp:
            new = json.load(resp)
    except (urllib.error.URLError, OSError, json.JSONDecodeError):
        return None
    new["expires_at"] = time.time() + int(new.get("expires_in", 3600))
    new.setdefault("refresh_token", data.get("refresh_token"))
    save_token(new)
    return new.get("access_token")


def load_token():
    """Access token vigente desde env o archivo local (con refresh automático)."""
    env = os.environ.get("SPOTIFY_ACCESS_TOKEN")
    if env:
        return env
    if not os.path.exists(TOKEN_PATH):
        return None
    try:
        data = json.load(open(TOKEN_PATH))
    except (json.JSONDecodeError, OSError):
        return None
    if data.get("expires_at", 0) > time.time():
        return data.get("access_token")
    return refresh_token()  # None si no se puede refrescar


def start_auth(port):
    """Inicia el flujo Authorization Code con PKCE. Devuelve la URL a abrir."""
    if not CLIENT_ID:
        return None
    now = time.time()
    # Idempotente: si ya hay un flujo vigente (<10 min), se reutiliza para que
    # todas las pestañas abiertas de /auth compartan el mismo state/verifier
    # y el callback nunca quede desincronizado.
    if (PENDING_AUTH.get("state") and PENDING_AUTH.get("verifier")
            and now - PENDING_AUTH.get("created_at", 0) < 600):
        state = PENDING_AUTH["state"]
        verifier = PENDING_AUTH["verifier"]
    else:
        state = secrets.token_urlsafe(16)
        verifier = secrets.token_urlsafe(64)
        PENDING_AUTH.clear()
        PENDING_AUTH.update({"state": state, "verifier": verifier,
                             "created_at": now})
    challenge = base64.urlsafe_b64encode(
        hashlib.sha256(verifier.encode()).digest()).rstrip(b"=").decode()
    query = urllib.parse.urlencode({
        "client_id": CLIENT_ID,
        "response_type": "code",
        "redirect_uri": f"http://127.0.0.1:{port}/callback",
        "scope": SCOPES,
        "state": state,
        "code_challenge_method": "S256",
        "code_challenge": challenge,
    })
    return f"https://accounts.spotify.com/authorize?{query}"


def finish_auth(code, state, port):
    """Intercambia el code del callback por un token y lo guarda."""
    if (PENDING_AUTH.get("state") != state or not PENDING_AUTH.get("verifier")
            or not code or not CLIENT_ID):
        return None
    req = urllib.request.Request(
        "https://accounts.spotify.com/api/token",
        data=urllib.parse.urlencode({
            "grant_type": "authorization_code",
            "code": code,
            "redirect_uri": f"http://127.0.0.1:{port}/callback",
            "client_id": CLIENT_ID,
            "code_verifier": PENDING_AUTH["verifier"],
        }).encode(),
        headers={"Content-Type": "application/x-www-form-urlencoded"},
    )
    try:
        with urllib.request.urlopen(req, timeout=8) as resp:
            new = json.load(resp)
    except (urllib.error.URLError, OSError, json.JSONDecodeError):
        return None
    new["expires_at"] = time.time() + int(new.get("expires_in", 3600))
    save_token(new)
    PENDING_AUTH.clear()
    return new.get("access_token")

MPRIS_DEST = "org.mpris.MediaPlayer2.spotify"
MPRIS_PATH = "/org/mpris/MediaPlayer2"
MPRIS_IFACE = "org.mpris.MediaPlayer2.Player"


def busctl_json(iface_method: str, *args: str):
    """Llama un método D-Bus vía busctl y devuelve el valor como Python."""
    cmd = [
        "busctl", "--user", "--json=short", "call",
        MPRIS_DEST, MPRIS_PATH, "org.freedesktop.DBus.Properties",
        "Get", iface_method, *args,
    ]
    try:
        out = subprocess.run(cmd, capture_output=True, text=True, timeout=5)
    except (FileNotFoundError, subprocess.TimeoutExpired):
        return None
    if out.returncode != 0:
        return None
    try:
        return json.loads(out.stdout)
    except json.JSONDecodeError:
        return None


def unwrap(value):
    """Extrae el dato Python de la estructura JSON de busctl."""
    if isinstance(value, dict):
        if "type" in value and "data" in value:
            return unwrap(value["data"])
        return {k: unwrap(v) for k, v in value.items()}
    if isinstance(value, list):
        # busctl a veces envuelve el valor en una lista de un elemento
        if len(value) == 1 and isinstance(value[0], dict):
            return unwrap(value[0])
        return [unwrap(v) for v in value]
    return value


def get_property(name: str):
    # Nota: este Spotify expone Properties.Get con firma "ss"
    # (interfaz + propiedad), así que se pasa el nombre de interfaz primero.
    return unwrap(busctl_json("ss", MPRIS_IFACE, name))


class State:
    """Estado cacheado con cálculo de posición (MPRIS Position es instantáneo)."""

    def __init__(self):
        self.lock = threading.Lock()
        self.cached = None
        self.cached_at = 0.0

    def now_playing(self):
        with self.lock:
            if time.time() - self.cached_at < 1.0 and self.cached is not None:
                return self.cached
        read_at = time.time()
        status = get_property("PlaybackStatus")
        metadata = get_property("Metadata") or {}
        position = get_property("Position")
        result = {
            "playing": status == "Playing",
            "status": status,
            "title": metadata.get("xesam:title"),
            "artist": ", ".join(metadata.get("xesam:artist") or []),
            "album": metadata.get("xesam:album"),
            "artUrl": metadata.get("mpris:artUrl"),
            "trackUri": metadata.get("xesam:url"),
            "trackId": metadata.get("mpris:trackid"),
            "lengthUs": metadata.get("mpris:length"),
            "positionUs": None,
        }
        if result["playing"] and position is not None:
            # Posición actual = Position leído + tiempo desde la lectura
            result["positionUs"] = int(position + (time.time() - read_at) * 1_000_000)
        with self.lock:
            self.cached = result
            self.cached_at = read_at
        return result


class Tracks:
    """Lista de canciones disponibles (cacheada 60 s) para el widget."""

    def __init__(self):
        self.lock = threading.Lock()
        self.cached = None
        self.cached_at = 0.0

    def get(self, limit=20):
        with self.lock:
            if time.time() - self.cached_at < 60 and self.cached is not None:
                return self.cached
        token = load_token()
        tracks = []
        if token:
            req = urllib.request.Request(
                f"https://api.spotify.com/v1/me/tracks?limit={limit}",
                headers={"Authorization": f"Bearer {token}"},
            )
            try:
                with urllib.request.urlopen(req, timeout=8) as resp:
                    data = json.load(resp)
                for item in data.get("items", []):
                    t = item.get("track") or {}
                    images = t.get("album", {}).get("images") or []
                    tracks.append({
                        "uri": t.get("uri"),
                        "title": t.get("name"),
                        "artist": ", ".join(a.get("name", "") for a in t.get("artists", [])),
                        "album": t.get("album", {}).get("name"),
                        "artUrl": images[0].get("url") if images else None,
                    })
            except (urllib.error.URLError, OSError, json.JSONDecodeError, AttributeError):
                tracks = []  # token inválido/expirado o sin red: lista vacía
        with self.lock:
            self.cached = tracks
            self.cached_at = time.time()
        return tracks


class Handler(BaseHTTPRequestHandler):
    state = State()
    tracks = Tracks()

    def _send_json(self, obj):
        payload = json.dumps(obj).encode("utf-8")
        self.send_response(200)
        self.send_header("Content-Type", "application/json; charset=utf-8")
        self.send_header("Access-Control-Allow-Origin", "*")  # juego WebGL
        self.send_header("Content-Length", str(len(payload)))
        self.end_headers()
        self.wfile.write(payload)

    def _send_html(self, html):
        payload = html.encode("utf-8")
        self.send_response(200)
        self.send_header("Content-Type", "text/html; charset=utf-8")
        self.send_header("Content-Length", str(len(payload)))
        self.end_headers()
        self.wfile.write(payload)

    def do_GET(self):  # noqa: N802
        route = self.path.split("?")[0]
        port = self.server.server_address[1]
        if route in ("/now-playing", "/nowplaying"):
            self._send_json(self.state.now_playing())
        elif route == "/tracks":
            self._send_json({"tracks": self.tracks.get()})
        elif route == "/token":
            self._send_json({"hasToken": load_token() is not None})
        elif route == "/auth":
            url = start_auth(port)
            if url:
                self.send_response(302)
                self.send_header("Location", url)
                self.end_headers()
            else:
                self._send_json({"error": "Falta client_id: define SPOTIFY_CLIENT_ID "
                                          "o usa --client-id (crea una app en "
                                          "developer.spotify.com/dashboard con redirect URI "
                                          f"http://127.0.0.1:{port}/callback)"})
        elif route == "/callback":
            query = urllib.parse.parse_qs(urllib.parse.urlparse(self.path).query)
            code = (query.get("code") or [""])[0]
            state = (query.get("state") or [""])[0]
            token = finish_auth(code, state, port) if code else None
            if token:
                self._send_html("<!doctype html><meta charset='utf-8'>"
                                "<body style='font-family:sans-serif'>"
                                "<h2>✅ Token de Spotify guardado</h2>"
                                "<p>Ya puedes cerrar esta página: el juego usará "
                                "/tracks y reproducirá la música.</p></body>")
            else:
                self._send_json({"error": "callback fallido: inicia el flujo con /auth "
                                          "en este mismo proceso del puente"})
        elif route == "/health":
            self._send_json({"ok": True})
        else:
            self.send_response(404)
            self.end_headers()

    def log_message(self, fmt, *args):  # silenciar logs HTTP
        pass


def main():
    global CLIENT_ID
    parser = argparse.ArgumentParser(description="Puente Spotify→Vulpes (MPRIS + OAuth)")
    parser.add_argument("--port", type=int, default=8765)
    parser.add_argument("--client-id", default="",
                        help="client_id de una app de Spotify (o env SPOTIFY_CLIENT_ID)")
    args = parser.parse_args()
    CLIENT_ID = args.client_id or os.environ.get("SPOTIFY_CLIENT_ID", "")
    if not CLIENT_ID:
        # Fallback: client_id guardado en ~/.config/spotify-bridge/config
        config_path = os.path.expanduser("~/.config/spotify-bridge/config")
        if os.path.exists(config_path):
            try:
                for line in open(config_path):
                    if line.strip().startswith("SPOTIFY_CLIENT_ID="):
                        CLIENT_ID = line.split("=", 1)[1].strip().strip("'\"")
            except OSError:
                pass

    server = ThreadingHTTPServer(("127.0.0.1", args.port), Handler)
    print(f"spotify-bridge escuchando en http://127.0.0.1:{args.port}/now-playing")
    if CLIENT_ID:
        print(f"Flujo OAuth listo: abre http://127.0.0.1:{args.port}/auth en el navegador")
    else:
        print("Sin client_id: /tracks vendrá vacío. Usa --client-id o SPOTIFY_CLIENT_ID "
              "para activar el flujo OAuth (/auth).")
    try:
        server.serve_forever()
    except KeyboardInterrupt:
        server.shutdown()


if __name__ == "__main__":
    main()
