#!/usr/bin/env bash
set -euo pipefail

ROOT_DIR="$(cd "$(dirname "${BASH_SOURCE[0]}")/.." && pwd)"
READY_FILE="$ROOT_DIR/docs/coord/.ready"

# 1. Lanzar A0 (Coordinador)
codex exec --full-auto -C "$ROOT_DIR" \
  "Eres A0 (Coordinador) de 'Vulpes Portal: Knot'. Lee docs/game/ y genera docs/coord/tasks.md, docs/coord/contracts/interfaces.md, docs/coord/locks.md y docs/coord/blockers.md. Al terminar, crea docs/coord/.ready. NO toques signaling-server/."

# 2. Lanzar A1–A6 en paralelo
for i in 1 2 3 4 5 6; do
  (
    sleep $((i * 3))
    until [[ -f "$READY_FILE" ]]; do sleep 5; done
    codex exec --full-auto -C "$ROOT_DIR" \
      "Eres el agente A${i} de 'Vulpes Portal: Knot'. Lee docs/coord/tasks.md, docs/coord/contracts/, docs/coord/handoffs/ y docs/coord/locks.md. Ejecuta solo tus tareas desbloqueadas. Si necesitas Unity CLI, usa ./scripts/unity-cli.sh (solo A6 debe compilar WebGL en builds/webgl-local/). NO toques signaling-server/."
  ) &
done

wait
EOF
