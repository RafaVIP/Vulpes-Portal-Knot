# Guía de onboarding y continuación (con Codex) — *Vulpes Portal: Knot*

Esta guía cubre cómo clonar, instalar y setear **Vulpes Portal: Knot** en **Linux** y **Windows** para seguir desarrollándolo tanto de forma manual como usando **Codex** (app de escritorio / CLI y flujo multiagente `A0–A6`).

---

## 1. Estado real del repositorio (lo que ya viene implementado)

El repositorio ya tiene una base amplia sobre la que Codex y los desarrolladores deben continuar (no partir desde cero):

* **Coordinación y especificación (`AGENTS.md`, `docs/coord/`, `docs/game/`):** tablero con `.ready`, `tasks.md`, `blockers.md`, `locks.md`, `contracts/interfaces.md`, seis handoffs (`A0-*.md`), el PDF técnico maestro y `master-spec.txt`.
* **Orquestación (`scripts/`):** `run-codex-agents.sh` (orquestador paralelo) y `unity-cli.sh` (wrapper con `flock` para modo batch).
* **Servidor de señalización (`signaling-server/`):** módulo Go con `go.mod`, `.env.example`, `readme.md`, `internal/rooms/` (`code.go`, `store.go` y tests), `cmd/` y `test-harness/`.
* **Proyecto Unity (`unity-project/`):**
  * URP 2D y configuración: `ProjectSettings/ProjectVersion.txt`, `Packages/manifest.json`, `Packages/packages-lock.json`, `KnotPipeline.asset`, `Renderer2D.asset`, `Tuning.asset`, `DefaultVolumeProfile.asset`.
  * Escenas: `00_Boot.unity`, `01_Lobby.unity`, `02_Game.unity`, `Bonus/Sprint.unity` y `Levels/N01.unity`–`N10.unity`.
  * Código C# (`Assets/Scripts/` + `Knot.asmdef`): 27 scripts que cubren `Abilities`, `Art`, `Atlas`, `Bestiary`, `CombatArts`, `Compass`, `Controller`, `Encounter`, `Expedition`, `FoxBeam`, `Hud`, `Interface`, `KnotGame`, `LinkedPortals`, `Motion`, `Network`, `Passage`, `Promenades`, `RiftEffects`, `Scenery`, `Session`, `Simulation`, `SkillPreview`, `Solo`, `Traversal`, `Tuning` y `World`.
  * WebGL y recursos: `Assets/Plugins/WebGL/` (`WebRtcBridge.jslib`, `Pad.jslib`), `Assets/Resources/` (sprites, fondos, `Bell.ogg`, `Umbral.ogg`, `LiberationSerif-Regular.ttf`), `Assets/Editor/BuildScript.cs`, tests en `Assets/Tests/` (`Editor` y `PlayMode`), `StreamingAssets/net-config.json` y `Tests/bridge.html`.

---

## 2. Requisitos previos (Linux y Windows)

* **Git** (y **Git LFS** si el historial suma binarios grandes).
* **Unity Hub** + **Unity 6 (`6000.7.1f1`)** con **WebGL Build Support** y soporte de plataforma del host.
* **Go** compatible con `signaling-server/go.mod`.
* **Codex** (app de escritorio y/o `codex` CLI autenticado en tu cuenta) para continuar el flujo `A0–A6`.
* **Solo en Linux / WSL2:** `bash`, `flock` (`util-linux`) y `pdftotext` (`poppler-utils`, opcional si regeneras `master-spec.txt`).

---

## 3. Instalación y seteo por plataforma

### Linux (Bash / Fish)

1. Clonar y entrar al repositorio:
   ```bash
   git clone <URL_DEL_REPO> Vulpes-Portal-Knot
   cd Vulpes-Portal-Knot
   ```
2. Verificar el servidor Go:
   ```bash
   cd signaling-server
   cp .env.example .env
   go test ./...
   cd ..
   ```
3. Configurar `UNITY_BIN` apuntando al Editor real `6000.7.1f1`:
   * **Bash:**
     ```bash
     export UNITY_BIN="$HOME/Unity/Hub/Editor/6000.7.1f1/Editor/Unity"
     ```
   * **Fish:**
     ```fish
     set -gx UNITY_BIN "$HOME/Unity/Hub/Editor/6000.7.1f1/Editor/Unity"
     set -U UNITY_BIN "$UNITY_BIN"
     ```
4. Asegurar permisos de ejecución y sesión de Codex:
   ```bash
   chmod +x scripts/unity-cli.sh scripts/run-codex-agents.sh
   codex --version
   ```

### Windows (PowerShell + WSL2 para scripts/Codex CLI)

1. Clonar y entrar al repositorio:
   ```powershell
   git clone <URL_DEL_REPO> Vulpes-Portal-Knot
   Set-Location Vulpes-Portal-Knot
   ```
2. Verificar el servidor Go:
   ```powershell
   Set-Location signaling-server
   Copy-Item .env.example .env -ErrorAction SilentlyContinue
   go test ./...
   Set-Location ..
   ```
3. **Codex y Unity en Windows:**
   * Para abrir y depurar escenas/prefabs en el Editor, usa **Unity Hub** con `unity-project` (`6000.7.1f1`).
   * Para usar **Codex app** apuntando a la carpeta local del repo, selecciona `Vulpes-Portal-Knot` como proyecto.
   * Para ejecutar `scripts/run-codex-agents.sh` y `scripts/unity-cli.sh` (que dependen de `flock` y Bash), trabaja dentro de **WSL2** exportando `UNITY_BIN` hacia la instalación de Unity accesible desde ese entorno.

---

## 4. Cómo continuar el desarrollo con Codex (paso a paso)

1. **Conciliar coordinación con el código real:** abre Codex en `Vulpes-Portal-Knot` (respetando `AGENTS.md`) y pide una auditoría de `docs/coord/tasks.md`, `docs/coord/blockers.md`, `docs/coord/locks.md` y `docs/coord/handoffs/A0-*.md` frente a lo ya existente en `unity-project/Assets/Scripts/` y `Scenes/`.
2. **Respetar fronteras y locks:**
   * No modifiques `signaling-server/` salvo que un bloqueo o contrato lo exija explícitamente.
   * Actualiza `docs/coord/locks.md` antes de editar escenas compartidas (`00_Boot.unity`, `01_Lobby.unity`, `02_Game.unity`, `Bonus/Sprint.unity`, `Levels/N01–N10.unity`) o `contracts/interfaces.md`.
   * Si corres múltiples agentes con `codex exec` (`./scripts/run-codex-agents.sh`), mantén **siempre** `./scripts/unity-cli.sh` para tests y builds WebGL (nunca dos `Unity -batchmode` en paralelo).
3. **Validar red y configuración:** revisa `unity-project/Assets/StreamingAssets/net-config.json` contra `signaling-server/readme.md` y prueba el flujo de señalización con `test-harness/`.
4. **Correr pruebas y build WebGL:**
   * **Linux/WSL2:** `./scripts/unity-cli.sh editmode` y `./scripts/unity-cli.sh webgl` (revisando logs en `builds/webgl-local/`).
   * **Editor:** ejecuta EditMode/PlayMode (`AtlasTests`, `RulesTests`, `BootTests`) y verifica `BuildScript`.
5. **Commits y push por rol:** haz `git pull --rebase`, sube solo archivos del alcance (sin `Library/`, `Temp/` ni `Logs/`) con prefijo de rol (`[A0]`, `[A2]`, `[A3]`, `[A6]`, etc.) y verifica `Tests/bridge.html` sirviendo el build WebGL por HTTP local.