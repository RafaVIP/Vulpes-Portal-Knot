# Movimiento, interfaz y exploración

En el menú, elegir **Explorar mapas**, cambiar de nivel con las flechas y elegir **Explorar en solitario**. El retrato activo indica el personaje inicial. Las flechas o WASD desplazan al personaje, Espacio salta, V alterna vuelo y Tab cambia de héroe. En mando se usan el stick izquierdo, R1, gatillo izquierdo y L1 respectivamente. Esc abre la pausa local y permite cambiar de mapa. La partida en línea continúa al abrir su menú.

El modo solitario crea un solo cuerpo, sin restricciones de hilo, sin grabar sobre la campaña y con las cuatro ranuras disponibles. Está pensado para recorrer el espacio, no para resolver la pelea final de dos jugadores. Las rutas cooperativas mantienen sus reglas de desbloqueo.

| Nivel | Mecánica y ambiente |
|---|---|
| 1 | Islas de iniciación, cerezos y pétalos |
| 2 | Cruce de ida y vuelta con cintas de bambú y hojas |
| 3 | Chimenea con pistones y brasas ascendentes |
| 4 | Péndulos, bifurcación y reloj en movimiento |
| 5 | Descenso de hielo con frenado progresivo y nevada |
| 6 | Puentes de luz intermitentes hacia el oeste y cristales flotantes |
| 7 | Ascenso por rebotes manteniendo salto y luciérnagas |
| 8 | Plataformas sobre rieles elípticos y fragmentos en fuga |
| 9 | Cuatro nodos en altura y corriente vertical central |
| 10 | Arena abierta con vórtice de baja gravedad y partículas giratorias |

Cada hoja de movimiento tiene seis cuadros de carrera y tres de salto, caída y aterrizaje. Motion.cs elige la pose con la velocidad y el contacto físico, sin modificar el tamaño del collider. La tipografía Liberation Serif conserva su licencia en Resources.

Validación de la copia aislada con el wrapper sin modificar. Se ejecutaron diez comprobaciones por inicializador temporal del editor, incluidas geometría nominal, fondos diferentes y dimensiones de las tres hojas. Unity registró salida 0. El EOF residual del wrapper produce 127 al terminar. En Chromium se abrieron los diez niveles en solitario y se probaron menú, partida local, salto, portal, pausa, vuelo y cambio de personaje. No se certificó el recorrido cooperativo completo ni el comportamiento de mandos físicos.
