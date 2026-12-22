# Contratos iniciales v1

Base de integración A2/A3/A5. Las firmas y formatos internos son propuestas de A0. El HTTP sigue [README §§3–5](../../../signaling-server/readme.md). A0 congela v1 tras validar con A2, A3 y A5 bajo lock, antes del cierre de A3/A5.

## Simulación sin transporte

- A2 define tipos C# independientes del navegador. Por paso fijo, la simulación consulta `IPlayerInputSource.TryRead(int playerId, uint tick, out InputFrame frame) -> bool` para P1 y P2 (1 y 2). Ausencia devuelve false y entrada neutra. InputFrame contiene playerId, tick, move y aim (pares x,y normalizados), pressed y held (bits 0–3 para ranuras 1–4, bit 4 reservado para salto). Los flancos se consumen una vez. El router valida desbloqueos, buffer y cooldown.
- A3 publica al terminar el paso mediante `IGameStateReceiver.Receive(GameState state) -> void`. Copia inmutable con tick, levelId, fase, dos jugadores (id, personaje, posición, velocidad, ranuras y cooldowns), hilo (tensión, desgaste, ruptura), nodos, checkpoint opcional, entidades dinámicas con ID estable, premios, jefe y bonus opcional con tiempo restante. Sin referencias a objetos Unity.
- Local obligatorio con dos fuentes Input System y receptor local. En remoto se propone host P1 autoritativo y guest P2. A5 envía JSON UTF-8 por RTCDataChannel con {v:1,type,tick,payload}, input del guest al host y state completo de vuelta. Alinear tick al primer estado del host, validar rol y versión, descartar duplicados y estados antiguos por sesión. Reiniciar contadores al renegociar. Sin HTTP por fotograma.

## Señalización A5

A2 suministra Assets/StreamingAssets/net-config.json con `{"signalingBaseUrl":"http://localhost:8787"}` para pruebas locales. A5 carga en ejecución, permite URL LAN y evita HTTP desde HTTPS. Código de seis caracteres del alfabeto 23456789ABCDEFGHJKLMNPQRSTUVWXYZ tras Trim y mayúsculas. R = /rooms/{code}. Cuerpos JSON en notación abreviada.

| Método y ruta | Cuerpo | Resultado |
|---|---|---|
| POST /rooms | {offer,ice:[]} | 201 {code,status:"active"} |
| GET R | — | 200 {status,offer,ice,save?} releíble |
| POST R/answer | {answer,ice:[]} | 200 {ok:true} |
| GET R/answer | — | 200 {status:"pending" o "ready",answer,ice} |
| POST R/ice | {role:"host" o "guest",ice:[…]} | 200 {ok:true,count} |
| POST R/save | {save} | 200 {code,status:"saved"} |
| POST R/resume | — | 200 {code,status:"active",save} |
| DELETE R | — | 200 {ok:true} solo eliminación explícita |

Offer y answer son descripciones SDP no vacías. Incluir candidatos iniciales disponibles en ice. Guest lee oferta activa y publica respuesta. Host consulta answer hasta ready. Ambos anexan candidatos por trickle y releen el recurso del par (guest GET R, host GET R/answer) cada 300–500 ms en lobby. Aplicar SDP una vez y encolar ICE hasta tener descripción remota, sin duplicar candidatos. Detener polling al abrir canal o salir. Informar 400 por datos inválidos y 429/503 por capacidad sin bucle de reintentos.

## Continuación

A3 captura y restaura, A5 transporta. Propuesta de save con schemaVersion=1, levelId, roster, progress (desbloqueos, nodos y premios), failureMode, checkpointId nullable y snapshot GameState. Validar versión, nivel e IDs antes de aplicar de forma conjunta. Excluir SDP, ICE y ajustes locales. Respetar MAX_BODY_BYTES del servidor (ejemplo 1048576 bytes incluido envoltorio). Ver B4 para el punto de restauración.

El host espera confirmación saved antes de cerrar, conserva código y permite reintentar ante error. El servidor mantiene datos en memoria, sin garantía tras reinicio. Resume usa el mismo código, descarta answer e ICE previos y devuelve save. Vaciar cachés locales y renegociar según B1. Nunca sustituir resume por crear o eliminar sala.
