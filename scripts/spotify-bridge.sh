#!/usr/bin/env bash
# spotify-bridge.sh — Arranca el puente Spotify→Vulpes y gestiona el login OAuth.
#
# - Lee el client_id de ~/.config/spotify-bridge/config (línea SPOTIFY_CLIENT_ID=...)
#   o del entorno SPOTIFY_CLIENT_ID.
# - Inicia el puente si no está corriendo.
# - Si no hay token OAuth, abre el navegador en /auth para autorizar (una sola vez;
#   después el token se refresca solo).
set -euo pipefail

DIR="$(cd "$(dirname "$0")/.." && pwd)"
PORT="${SPOTIFY_BRIDGE_PORT:-8765}"
CONFIG="${XDG_CONFIG_HOME:-$HOME/.config}/spotify-bridge/config"
TOKEN_FILE="${XDG_CONFIG_HOME:-$HOME/.config}/spotify-bridge/token.json"

CLIENT_ID="${SPOTIFY_CLIENT_ID:-}"
if [ -z "$CLIENT_ID" ] && [ -f "$CONFIG" ]; then
    CLIENT_ID="$(grep -E '^SPOTIFY_CLIENT_ID=' "$CONFIG" | tail -1 | cut -d= -f2- | tr -d ' "'"'"'')"
fi

# 1. Iniciar el puente si no está corriendo
if ! curl -s "http://127.0.0.1:$PORT/health" >/dev/null 2>&1; then
    echo "Iniciando spotify-bridge en el puerto $PORT..."
    setsid nohup python3 "$DIR/scripts/spotify-bridge.py" --port "$PORT" \
        ${CLIENT_ID:+--client-id "$CLIENT_ID"} \
        >/tmp/spotify-bridge.log 2>&1 < /dev/null &
    sleep 1.5
fi

# 2. Login OAuth solo la primera vez (o si el token se borró)
if [ -f "$TOKEN_FILE" ] && [ "$(curl -s "http://127.0.0.1:$PORT/token" | grep -c '"hasToken": true')" -gt 0 ]; then
    echo "✅ Puente activo con token OAuth. El widget de Vulpes ya puede usar /tracks y reproducir."
    exit 0
fi

if [ -z "$CLIENT_ID" ]; then
    echo "⚠️ Sin client_id: el puente corre pero /tracks vendrá vacío."
    echo "   Crea una app en https://developer.spotify.com/dashboard con redirect URI"
    echo "   http://127.0.0.1:$PORT/callback y guarda en $CONFIG:"
    echo "   SPOTIFY_CLIENT_ID=tu_client_id"
    exit 0
fi

echo "Abriendo la página de autorización de Spotify..."
xdg-open "http://127.0.0.1:$PORT/auth" >/dev/null 2>&1 || \
    echo "   Abre manualmente: http://127.0.0.1:$PORT/auth"
echo "Autoriza en el navegador; el token se guardará solo y ya no repetirás este paso."
