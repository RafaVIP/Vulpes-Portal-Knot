# Segunda integración · arte y WebGL

Abrir 00_Boot. El menú ofrece campaña, red y exploración sin guardar. Las flechas del retrato cambian el personaje destacado. En exploración N1 conserva el dúo inicial y N2–10 admiten tres parejas. Los controles de juego se mantienen. El altar acepta Intro y G. Los nodos de N4, N6 y N9 requieren seis metros de hilo. Los arcos y el bonus se activan por proximidad de ambos jugadores. Para entrar al bonus hay que mantener abajo en el portal rosa.

## Implementación

- Atlas.cs contiene los diez recorridos, los nodos y las salidas. Las islas usan superficies unidireccionales. Scenery.cs, Art.cs e Interface.cs gestionan ilustraciones originales generadas para este proyecto, tres ambientes, movimiento de sprites, música y avisos.
- Abilities.cs separa las doce acciones por personaje y ranura. Encounter.cs controla el vigía, los proyectiles, escudos, riel y representación de Messifer. Los tiempos de los efectos se replican en GameState y los transitorios se limpian al guardar.
- Se instaló com.coplaydev.unity-mcp v10.0.0 en Packages y el servidor stdio en Codex local. No se distribuye la configuración personal. El editor abierto debe resolver el paquete y tener el puente stdio activo para que el servidor lo detecte.

## Evidencia y límites

- Unity 6000.7.1f1 generó la compilación WebGL de prueba mediante una copia del proyecto y del wrapper sin cambios para respetar la sesión de Unity abierta. El wrapper termina en EOF y devuelve 127 después de que el proceso de Unity registre código 0. La prueba WebGL se verificó cargando los artefactos en Chromium. No se versionan builds ni cachés.
- Seis métodos de prueba invocados directamente desde un inicializador temporal de la copia de QA pasaron. Cubren umbrales, progresión, votos, restauración, limpieza de efectos y alcance teórico de los nodos. El wrapper no produjo XML. El cálculo de saltos no demuestra que dos jugadores completen cada ruta.
- Se visitaron los diez mapas desde exploración en navegador. Se detectó señal de audio con Web Audio. Hay avisos de metadatos durante la carga. Se comprobó conexión, intercambio de input y state, guardado y reanudación de dos clientes WebGL en Chromium con HTTP simulado. El servidor Go no se ejecutó ni se alteró.
- Sigue pendiente la campaña jugada de principio a fin, probar mandos físicos, latencia WAN y el servidor real. Las habilidades aún no cubren todas las interacciones del GDD, en especial los haces, bloques móviles, el péndulo y las variantes de enemigo. El jefe sigue una secuencia simplificada. Las animaciones usan sprites enteros con desplazamiento y rotación.
