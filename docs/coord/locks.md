# Scene & File Locks

Formato: `| Recurso | Agente | Estado | Desde (UTC) | Nota |`

| Recurso | Agente | Estado | Desde (UTC) | Nota |
| :--- | :--- | :--- | :--- | :--- |
| `ProjectSettings/` | - | libre | - | Solo A2 al iniciar; luego cambios aprobados por A0 |
| `unity-project/Assets/Scenes/00_Boot.unity` | - | libre | - | |
| `unity-project/Assets/Scenes/01_Lobby.unity` | - | libre | - | |
| `unity-project/Assets/Scenes/02_Game.unity` | - | libre | - | |
| `docs/coord/contracts/interfaces.md` | - | libre | - | A0 decisiones B1–B5 (2026-12-22T07:00:11Z a 2026-12-22T07:01:27Z). A0 registró v1 inicial (inicio 2026-12-22T06:56:56Z UTC), liberado 2026-12-22T06:57:51Z.  Congelar v1 antes de que A3/A5 cierren |
| `unity-project/Assets/Scenes/Levels/N01…N10.unity` | - | libre | - | A3, una fila por escena antes de editar |
| `unity-project/Assets/Scenes/Bonus/*.unity` | - | libre | - | A3, una fila por dimensión |
| `unity-project/Assets/Prefabs/{Player,PurpleThread,Portal,CheckpointArch,Hud,Lobby}.prefab` | - | libre | - | A2/A3/A4/A5, separar por archivo |

Rutas nuevas propuestas. Antes de editar, registrar ruta exacta, agente, ocupado y hora UTC. Respetar reservas existentes. Al terminar, devolver a libre y anotar entrega. Incluir el .meta en la misma reserva.
