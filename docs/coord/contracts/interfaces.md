# Contratos iniciales v1

Base de integración A2/A3/A5. Las firmas y formatos internos son la base acordada por A0 para el prototipo. El HTTP sigue [README §§3–5](../../../signaling-server/readme.md). A0 congela v1 tras validar con A2, A3 y A5 bajo lock, antes del cierre de A3/A5.

## Simulación sin transporte

- A2 define tipos C# independientes del navegador. Por paso fijo, la simulación consulta `IPlayerInputSource.TryRead(int playerId, uint tick, out InputFrame frame) -> bool` para P1 y P2 (1 y 2). Ausencia devuelve false y entrada neutra. InputFrame contiene playerId, tick, move y aim (pares x,y normalizados), pressed y held (bits 0–3 para ranuras 1–4, bit 4 reservado para salto). Los flancos se consumen una vez. El router valida desbloqueos, buffer y cooldown.
- A3 publica al terminar el paso mediante `IGameStateReceiver.Receive(GameState state) -> void`. Copia inmutable con tick, levelId, fase, dos jugadores (id, personaje, posición, velocidad, ranuras y cooldowns), hilo (tensión, desgaste, ruptura), nodos, checkpoint opcional, entidades dinámicas con ID estable, premios, jefe y bonus opcional con tiempo restante. Sin referencias a objetos Unity.
- Local obligatorio con dos fuentes Input System y receptor local. En remoto se usa host P1 autoritativo y guest P2. A5 envía JSON UTF-8 por RTCDataChannel con {v:1,type,tick,payload}, input del guest al host y state completo de vuelta. Alinear tick al primer estado del host, validar rol y versión, descartar duplicados y estados antiguos por sesión. Reiniciar contadores al renegociar. Sin HTTP por fotograma.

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

A3 captura y restaura, A5 transporta. Objeto save con schemaVersion=1, levelId, roster, progress (desbloqueos, nodos y premios), failureMode, checkpointId nullable y snapshot GameState. Validar versión, nivel e IDs antes de aplicar de forma conjunta. Excluir SDP, ICE y ajustes locales del progreso permanente. Respetar MAX_BODY_BYTES del servidor (ejemplo 1048576 bytes incluido envoltorio). Ver B4 para el punto de restauración.

El host espera confirmación saved antes de cerrar, conserva código y permite reintentar ante error. El servidor mantiene datos en memoria, sin garantía tras reinicio. Resume usa el mismo código, descarta answer e ICE previos y devuelve save. Vaciar cachés locales y renegociar según B1. Nunca sustituir resume por crear o eliminar sala.

## Decisiones de integración de A0

- B3 y B4 de [decisiones](../blockers.md) fijan controles y puntos de captura. El bit 4 representa salto. Guardar solo el estado de juego del punto seguro. Añadir campaignComplete (bool) para la victoria final. Al restaurar, reconstruir entidades por ID y limpiar entradas y cooldowns transitorios.
- B5 usa canal fiable ordenado. Tick de input es secuencia creciente del guest, tick de state es paso del host. El adaptador consume en el próximo paso disponible y reasigna al tick de simulación. Retener ejes y held hasta 150 ms, consumir pressed una sola vez por muestra y luego neutralizar si falta entrada. El guest interpola con 100 ms de retraso. Tras 2 s sin mensajes o cierre del canal, suspender simulación y bonus, mostrar desconexión y ofrecer al host guardar y volver al lobby. Reanudar por B1. El modo local omite este adaptador.

### B1 · Ensayo de compatibilidad pendiente

1. Guest que elige Continuar espera al host. Host lee la sala saved y conserva en memoria el progreso sin metadatos de conexión. Ejecuta resume sin cuerpo y valida save. No reutiliza la oferta inicial.
2. Con un peer nuevo, host crea oferta y retiene ICE. Publica mediante save el mismo progreso con un campo temporal session={id,offer} de ID nuevo. Ejecuta resume de nuevo y verifica id y progreso. Solo entonces anuncia que el invitado puede entrar y envía ICE por trickle. No alterar las rutas ni el cuerpo de resume.
3. Guest lee GET R activo y usa exclusivamente save.session.offer en Continuar. Si falta, muestra espera y permite cancelar. Sigue el flujo normal de answer e ICE. Los guardados ordinarios eliminan session. No registrar SDP en logs.
4. Este ensayo presupone que GET expone save tras resume. Si falla, intentar devolver la sala a saved con el progreso original si está activa, comprobar respuesta y comunicar si quedó sin confirmar. No repetir automáticamente el ciclo ni crear otra sala.
