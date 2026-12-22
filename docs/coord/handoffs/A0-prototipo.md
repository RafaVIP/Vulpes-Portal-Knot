# Primera integración de las decisiones B1–B6

Abrir unity-project con Unity 6000.7.1f1 y ejecutar Assets/Scenes/00_Boot.unity. La cámara y el controlador persisten. Las escenas aditivas son contenedores vacíos y World genera las plataformas en ejecución. En el lobby elegir pareja local o continuar. El guardado local ocupa una ranura de PlayerPrefs.

| Acción | P1 | P2 | Mando |
|---|---|---|---|
| Mover | Flechas | WASD | Stick izquierdo |
| Saltar | Espacio | F | R1 |
| Ranuras | 1–4 | H J K L | Cruz, círculo, triángulo, cuadrado |
| Votar en altar | Intro | G | L1 |

Reunir los rombos de ambos lados y volver juntos al portal derecho. Para llegar al riel con Vulpes mantener arriba y activar la primera ranura. Ambos pulsan abajo junto al marcador rosa de N4 o N7 para entrar al sprint. El invitado remoto usa controles P1 en su equipo. La URL del lobby apunta al servicio existente.

## Verificación

- Unity compiló el proyecto con el wrapper. Se invocaron directamente los cuatro métodos de RulesTests durante una carga de editor con un inicializador temporal, retirado tras verificar KNOT_CHECKS_PASS. El wrapper usa -quit, no produjo XML y su EOF final devuelve 127. BootTests de PlayMode queda sin ejecutar.
- Servir unity-project por HTTP local y abrir Tests/bridge.html en Firefox. Dos contextos aislados con RTCDataChannel real y fetch simulado comprobaron ping, guardado y dos reconexiones bajo el mismo código. PASS no certifica el servidor Go, NAT ni integración IL2CPP. B1 sigue abierto.
- Solo A6 genera WebGL final. Falta verificar en navegador el juego completo, incluidos guardado remoto y la carga de configuración.

## Límites de la entrega

Prototipo de las reglas, con escenarios de prueba que comparten geometría y cantidades de nodos del tablero. Pendientes mapas artesanales, prefabs, arte y audio finales, remapeo, enemigos, variantes completas de habilidades y fases del jefe, fricción por bordes, persistencia visual del portal móvil y pruebas de latencia. La simulación usa captura y restauración del estado seguro. El canal usa secuencia por mensaje y suavizado de posición en el invitado. Falta calibrar la interpolación a 100 ms. El rol remoto y el guardado deben verificarse antes de congelar v1.
