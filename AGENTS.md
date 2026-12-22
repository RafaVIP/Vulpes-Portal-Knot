# Contexto maestro — Vulpes Portal: Knot

Este repositorio combina una estructura base YA creada con un videojuego en **Unity 6 (6000.7.1f1) WebGL** que debe implementarse **desde cero** dentro de `unity-project/`.
- **Control de versiones (Git/GitHub):** este repositorio ya está conectado a GitHub. Antes de hacer commit/push, ejecuta `git status` y `git pull --rebase` si corresponde, agrega solo los archivos de tu alcance (sin subir `Library/`, `Temp/`, `Logs/` ni binarios pesados no rastreados), crea un commit con prefijo claro (ej. `[A0] init coordination board and contracts`) y haz `git push`.

## 1. Qué ya existe (NO recrear ni sobrescribir)
- `docs/game/`: especificación del juego (`Documento Técnico Maestro – Vulpes & Friends_ Rift Knots.pdf` y `master-spec.txt`). Es la fuente de verdad de diseño.
- `docs/coord/`: coordinación entre agentes (`tasks.md`, `contracts/`, `handoffs/`, `locks.md`, `blockers.md`, `.ready`).
- `signaling-server/`: servidor de señalización en Go YA estructurado (`cmd/`, `internal/`, `test-harness/`, `.env.example`, `go.mod`, `readme.md`). **PROHIBIDO modificarlo o reescribirlo.**
- `scripts/unity-cli.sh`: wrapper serializado con `flock` para ejecutar Unity CLI (`UNITY_BIN=/home/felo/Unity/Hub/Editor/6000.7.1f1/Editor/Unity`).
- `scripts/run-codex-agents.sh`: orquestador de agentes `A0` y `A1–A6`.
- `builds/webgl-local/`: destino de compilación WebGL y logs de Unity CLI.

## 2. Qué debe implementarse desde cero
- Todo el proyecto Unity dentro de `unity-project/` (escenas `00_Boot`, `01_Lobby`, `02_Game`, prefabs, `ScriptableObjects`, scripts C#, `WebRtcBridge.jslib`, `net-config.json` en `StreamingAssets`, tests EditMode/PlayMode y `Assets/Editor/BuildScript.cs`).
- Simulación desacoplada de WebRTC mediante interfaces (`IPlayerInputSource`, `IGameStateReceiver`).
- El cliente de red en Unity debe alinearse con el contrato HTTP de `signaling-server/readme.md` (salas con código de 6 caracteres, trickle ICE, `save` y `resume`).

## 3. Reglas obligatorias para todos los agentes
1. Inspecciona primero `docs/game/master-spec.txt` (si existe) y `signaling-server/readme.md` antes de diseñar o programar.
2. Usa **siempre** `./scripts/unity-cli.sh` para correr tests o builds de Unity CLI (nunca invoques `Unity` directamente en paralelo).
3. Solo **A6** debe generar builds finales de WebGL en `builds/webgl-local/`.
4. Registra y libera locks en `docs/coord/locks.md` antes de tocar escenas `.unity`, `ProjectSettings/` o `docs/coord/contracts/interfaces.md`.
5. No inventes requisitos que contradigan `docs/game/`; si falta un detalle crítico, regístralo en `docs/coord/blockers.md`.
EOF
