# Primera pasada · Unity 6000.7.1f1 WebGL

.ready habilita coordinación. Todo pendiente. — indica inicio inmediato. Cerrar cada fila con evidencia reproducible en handoffs/ por ID. Las series se cierran por elemento. B remite a [decisiones de A0](blockers.md).

| ID | Depende de | Entrega verificable |
|---|---|---|
| A2.1 | — | Inicializar unity-project/ con Packages y ProjectSettings, URP 2D, Physics2D, Input System, Test Framework y destino WebGL. Verificar importación limpia. |
| A2.2 | A2.1 | Crear Assets/Scenes/{00_Boot,01_Lobby,02_Game}.unity en ese orden y probar navegación local. Game aloja niveles aditivos. |
| A2.3 | A2.1 | Definir DTO, IPlayerInputSource e IGameStateReceiver según [v1](contracts/interfaces.md). Probar con dobles sin WebRTC. |
| A2.4 | A2.1 | Crear Assets/StreamingAssets/net-config.json y verificar lectura de signalingBaseUrl. |
| A2.5 | A2.2,A2.4 | Preparar Assets/Editor/BuildScript.cs con método estático documentado para A6. Validar lista de escenas y configuración sin generar build final. |
| A1.1 | — | Documentar controles y tabla de parámetros para B3. |
| A1.2 | — | Verificar matriz de parejas y habilidades por nivel de B2. |
| A1.3 | — | Probar en diseño los casos de retorno, fallo y continuación de B4. |
| A1.4.N | — | Una ficha por N1–N10 con rutas, nodos, ritmo y prueba de salida según §§6–8. Revisar N5/N10 con A1.2. |
| A2.6 | A2.3,A1.1 | Implementar GameSettings y fuentes locales remapeables P1/P2 con buffer, mira, inversión y zona muerta. Probar entradas simultáneas. |
| A3.1 | — | Escribir casos de prueba del hilo, portales y fallo según §§2 y 5. Revisar v1 con A2. |
| A3.2 | A2.6,A3.1 | Probar locomoción del dúo y PurpleThreadController con ruptura por distancia, desgaste físico y reparación sin reloj global. |
| A3.3 | A3.2 | Probar PortalSurfaceAnchor en glifos móviles, alcance limitado y herencia de velocidad. |
| A3.4.K | A3.3,A1.2 | Implementar AbilitySlotRouter y verificar cada kit K de §4 en entorno y combate con desbloqueos N1/3/6/8. |
| A3.5 | A3.2,A1.3 | Probar reinicio completo por defecto, arco opcional y restauración de snapshot con ajustes de tiempo normalizados. |
| A3.6 | A3.5,A2.2 | Probar bonus aditivo de 25–60 s con premios y expulsión sin pérdida del exterior. |
| A3.7.N | A1.4.N,A3.4.K aplicables,A3.5,A2.2 | Montar y recorrer cada nivel con altares y salida por nodos. Para bonus exigir A3.6. Para N10 probar tres fases de Messifer tras A3.8. |
| A3.8 | A3.4.K todos,A1.2 | Probar las tres fases del jefe en arena aislada con cuatro pilares, pinchos y vórtice. |
| A4.1 | — | Entregar guía visual y sonora con cuatro estados del hilo y glifos por dispositivo. |
| A4.2 | A4.1,A2.2,A2.6 | Conectar opciones, selector de fallo y lobby local/remoto. Probar remapeo y glifos. |
| A4.3 | A4.1,A3.2 | Integrar prefabs 2D, HUD, hilo y alertas audibles sincronizadas con tensión. |
| A4.4 | A4.3,A3.6 | Probar CoopCamera2D elástica, parallax y transiciones de paleta y audio al bonus. |
| A5.1 | — | Preparar ejemplos HTTP por rol y preparar prueba B1 y validar B5. |
| A5.2 | A2.4 | Implementar cliente HTTP y verificar salas, answer, trickle, límites y cancelación con respuestas simuladas. |
| A5.3 | A5.2,A2.3,A2.2 | Conectar Assets/Plugins/WebGL/WebRtcBridge.jslib y LobbyController. Verificar input/state y fin de polling al abrir canal con dobles. |
| A5.4 | A5.3,A3.5,A5.1 | Ejecutar B1 en navegador con A6 tras A6.3. Exigir mismo código y progreso sin ICE anterior para cerrar. |
| A0.1 | A2.3,A3.1,A5.1 | Congelar v1 bajo lock (B1 experimental hasta A5.4) antes del cierre global de A3 y A5. |
| A6.1 | — | Preparar matriz EditMode, PlayMode y navegador con resultados esperados locales y P2P. |
| A6.2 | A6.1,A2.3 | Ejecutar tests de contratos y repetir por entrega con regresiones de gameplay y escenas. |
| A6.3 | A2.5,A5.3,A4.2 | Generar build de prueba y comprobar dos pestañas, LAN, trickle y apertura del canal. |
| A6.4 | A6.2,A6.3,A0.1,A3.7.N todos,A4.4,A5.4 | Generar WebGL final en builds/webgl-local/. Registrar versión, logs, recorrido local, reconexión y continuación remota. |

## Reglas de entrega

Leer primero [GDD](../game/master-spec.txt) y [README](../../signaling-server/readme.md). Respetar AGENTS.md y [locks](locks.md) antes de tocar escenas, prefabs compartidos, ProjectSettings o interfaces. Liberar al finalizar. No cambiar signaling-server/, docs/game/ ni scripts/.

Usar exclusivamente ./scripts/unity-cli.sh con UNITY_BIN=/home/felo/Unity/Hub/Editor/6000.7.1f1/Editor/Unity para Unity CLI. Solo A6 genera builds finales.

A1–A6 al cerrar cada tarea ejecutan git status y git pull --rebase si corresponde. Agregar solo rutas propias y .meta asociados, excluir Library/, Temp/, Logs/, builds y binarios pesados no rastreados. Revisar git diff --cached, crear commit con prefijo del agente ([A1], [A2], [A3], [A4], [A5] o [A6]) y tarea, comprobar git status y ejecutar git push. Registrar cualquier bloqueo sin descartar trabajo ajeno.
