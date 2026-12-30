# Historial de versiones

Cada entrada corresponde a un push a `main`. La numeración es interna y comienza con la primera compilación local verificada en Windows. Los enlaces identifican los cambios del juego incluidos en cada entrega.

### 0.55.5 · Cambios de héroe en la persecución

- En La última página, ambos corredores mantienen la separación visual cuando eligen héroes distintos o cambian de personaje en momentos diferentes.

### 0.55.4 · Corredores en dúo

- Cuando ambos jugadores usan el mismo héroe en la persecución final, sus figuras y etiquetas se separan en pantalla al acercarse. Los saltos, las colisiones y el avance conservan las posiciones reales.

### 0.55.3 · La última página

- La escena que abre la persecución muestra el nombre de Messifer con doble ese.
- En dúo, las etiquetas P1 y P2 se separan al correr juntos y el progreso sigue al último corredor. El diálogo y el mensaje de victoria se dirigen a ambos jugadores.
- El indicador muestra el 100 % al llegar al libro, cuando todos los jugadores han aterrizado en el altar.

### 0.55.2 · Visibilidad de los ataques de los jefes

- La barra del Médico de la Peste deja espacio a la onda y a las descargas ascendentes. El aviso de veneno aparece en el lugar del nombre de la arena.
- La barra y los avisos de Messifer se sitúan debajo del altar. Se eliminan las etiquetas duplicadas de ambos jefes en sus arenas, en solitario y en dúo.

### 0.55.1 · Picado de Madremonte

- En la segunda fase, la barra de Madremonte y el aviso de raíces quedan bajo la plataforma. Se oculta la etiqueta duplicada de la jefa y se mantienen las de sus guardianes en solitario y en dúo.

### 0.55.0 · La caída del pilar

- Madremonte conserva su embestida, lanza tres hojas y ataca con una lanza. A media vida añade un picado diagonal de dos corazones e invoca dos guardianes. Ambos deben caer para romper su protección.
- El bosque adopta el cielo y la paleta de Fractura en Movimiento al caer la guardiana. El bestiario permite ver las cinco acciones.
- El menú muestra tres elixires sellados y los fragmentos hallados en el refugio de Messifer. Los efectos de vida, movimiento y cadencia quedan preparados sin objetivos de desbloqueo ni niveles secretos nuevos.

### 0.54.3 · Escudos en el mapa

- En Terrazas de Relevo y El Nudo del Abismo el escudo sobre el primer nodo muestra el mismo icono que en el HUD. Conserva su posición y su efecto.

### 0.54.2 · Ataques del bestiario en pantalla completa

- Corregidos los fotogramas vacíos del Novicio, Taladro, Carámbano y Molde de Granizo. Las ondas y los disparos en cruz caben en la vista previa.
- El visor muestra la cadena del Incensario, las cargas y los saltos con su ritmo de combate. El Corsario suelta un solo barril y los enemigos de la persecución miran hacia el ataque.
- Messifer usa su guadaña y las grietas de azufre del combate. Se ajustaron los efectos del Médico de la Peste y la trayectoria de las hojas de Madremonte.

### 0.54.1 · Animaciones del bestiario

- Las articulaciones de los jefes y los proyectiles giran dentro de la ficha. Las ondas se recortan al llegar al límite del visor y los enemigos pequeños se muestran más grandes.

### 0.54.0 · Bestiario animado

- El menú de inicio reúne 55 enemigos en el Bestiario. Las fichas muestran una descripción, la vida, el daño del ataque y los tiempos de preparación y ejecución sin bonificaciones. La vida se expresa como intervalo cuando varía dentro del mismo nivel.
- Las animaciones se repiten automáticamente. En las fichas con varias técnicas se puede cambiar de ataque con los botones junto al nombre o con la barra espaciadora.
- Usa las flechas horizontales para cambiar de nivel y las verticales para elegir enemigo. Con mando, LB y RB cambian de sección. La sección «Jefes y desenlace» incluye las invocaciones y la persecución final.

### 0.53.4 · Barras de vida al cambiar el zoom

- El Campanero del Nudo y los demás enemigos buscan otra fila libre si el minimapa y otras barras bloquean ambos lados. La prueba de dúo cubre el borde superior con 32 metros de separación vertical.

### 0.53.3 · Barras de vida y calderos

- El nombre y la vida del Centinela de Sello y de los demás enemigos respetan el espacio de los 21 calderos. La zona reservada sigue el zoom de la cámara y permanece estable mientras cambia la llama.

### 0.53.2 · Fuego de los calderos

- Los 21 calderos tienen fases independientes. El Alba conserva su fuego violeta, la Cantera tiene llamas rápidas de fragua y el Abismo combina un núcleo oscuro con bordes magenta.
- Los dos calderos junto al muro inferior del Abismo se ven delante de los tubos del órgano. La revisión gráfica compara tres instantes por caldero.

### 0.53.1 · Perfiles guardados y volumen

- Al cargar un perfil que tenía WASD en el primer grupo, el modo solitario conserva WASD para desplazarse y las flechas para apuntar. La guía de pausa muestra las asignaciones activas.
- El signo de bajar volumen se dibuja directamente para que aparezca también en WebGL. Los números del teclado numérico respetan las reasignaciones de la fila superior.

### 0.53.0 · Combate, controles y ascensores de Escarcha

- En solitario, WASD mueve al personaje y las flechas o el ratón apuntan los portales y el hielo. Las teclas 1 a 4 admiten sus equivalentes numéricos. Desde pausa se pueden reasignar controles y ajustar el volumen.
- El primer ascensor del Valle espera a los pasajeros. El primer nodo está al pie del descenso y el segundo activa el ascensor de regreso al completar la pareja. Los ascensores de salida requieren todos los nodos. Los de acceso siguen disponibles.
- Las caídas de 20 a menos de 30 m cuestan un corazón, o dos a Panda. Cada 10 m adicionales suman la misma penalización. Hay 17 bordes de despegue ajustados en los niveles 3, 7, 8, 9 y 10.
- Los enemigos móviles pueden perseguir entre plataformas desde el sexto nivel. Se acortan las esperas, se refuerzan los gólems y los tambores, y se ajustan el granizo, el viento, los arpones, las anclas, los proyectiles y el bloqueo frontal del escudero.
- El rayo de Vulpes inflige 4 de daño. Panda puede golpear hacia abajo. Cada protagonista reacciona de forma distinta al daño. Se corrigen los retratos y el medio corazón de Panda.
- Nuevos atajos diagonales en los niveles 6 y 8, barreras de dash en 8 y 9, muros de jade en 8 y 10 y llamas animadas en los cuatro braseros del Alba.
- El menú difiere la carga de ilustraciones. La publicación precarga WebAssembly y permite reutilizar bloques de datos idénticos entre versiones.

### 0.52.0 · Revisión visual de los niveles 1 a 9

- Cada sección del paisaje conserva su propia textura al dibujarse junto a las demás.
- La salida de la torre del nivel 8 comparte abertura con el último relevo. Los nodos del bosque y de la tormenta se distinguen mejor de los portales.
- Nuevos detalles en el campanario, el bambusal, la fundición, los relojes, el hielo, el observatorio, el bosque, los conductos y los telares.
- Para revisar los encuadres a 1920 × 1080 con la cámara del juego, ejecuta `./scripts/unity-cli.sh atlas-review` con GPU. Las imágenes se guardan en `builds/webgl-local/atlas-review/`.

### 0.51.0 · El Nudo del Abismo y cartografía

- Los portales de relevo tienen una sola abertura animada por plataforma. Se retiraron los anillos pintados y la nube estelar del Nudo.
- El órgano, las columnas y las cortinas del nivel 10 se dibujan a escala. Diez braseros tienen fuego violeta y chispas.
- El mapa y el minimapa muestran el paisaje de los diez capítulos, los accesos y las plataformas activas.

### 0.50.0 · 27 de diciembre de 2026 · Detalle de escenarios

- Los diez capítulos incorporan bordes grabados y trampas con formas propias. Los braseros de la Cantera tienen fuego y chispas animadas.
- Los portales de las plataformas y las habilidades muestran corrientes en espiral. Los muros verdes se deshacen en esquirlas al romperlos con Panda.
- Los fondos de campaña se renderizan a 80 píxeles por metro en secciones de 20 metros. La vista normal de 14 metros de alto dispone de 1120 píxeles.
- Se mejora la nitidez del paisaje y de los atlas decorativos en WebGL sin cambiar las colisiones.

### 0.49.0 · 26 de diciembre de 2026 · Decoración de los doce entornos

- Los diez mapas y las salas del Claustro de Cuarentena y la Catedral del Nudo cuentan con diez piezas propias por entorno. Seis atlas reúnen las 120 ilustraciones.
- Las telas se mecen, los mecanismos giran y las luces reaccionan al paso de los personajes y al enlace de portales. Las piezas son decorativas y conservan las colisiones originales.
- [Cambios del juego](https://github.com/RafaVIP/Vulpes-Portal-Knot/commit/dcc0509dfbe4f0eeeb159a4a2b800ca86d1b4b01) · 125 pruebas EditMode superadas y compilación WebGL verificada.

### 0.48.1 · 24 de diciembre de 2026 · Ataques y apoyo de los enemigos en pantalla completa

- Las estelas se dibujan detrás de los enemigos. El jabalí y el lobo ajustan el apoyo de las patas según la pose.
- El Médico de la Peste despeja la máscara al lanzar la descarga y los tres proyectiles crecen al separarse. La Madremonte lanza hojas con nervaduras que se distinguen de los nodos.
- Messifer se inclina al atacar mientras gira la guadaña. Las botas tienen más detalle y se ocultan progresivamente en vuelo. Se conservan los tiempos, el daño y las zonas de impacto.

[Cambios del juego](https://github.com/RafaVIP/Vulpes-Portal-Knot/commit/4963e23) · 123/123 pruebas EditMode · Pruebas JS de dúo y mando · WebGL compilado.

### 0.48.0 · 24 de diciembre de 2026 · Retratos de dúo y movimiento de enemigos

- En el selector de dúo, Vulpes lleva la cola hacia el exterior como P1 y P2. La vista previa de habilidades también respeta el espacio del compañero.
- Murciélagos, jabalíes, faroles, lobos y medusas animan sus articulaciones entre poses. Las mallas se reutilizan entre salas y solo se actualizan dentro del campo de visión y su margen.
- Se ajustan la nitidez de los enemigos y la tela de los jefes, el movimiento de los brazos del Médico y Messifer, la aparición del nivel 7 y las poses de la persecución final. Se mantienen las reglas de combate.

[Cambios del juego](https://github.com/RafaVIP/Vulpes-Portal-Knot/commit/e60c281) · 122/122 pruebas EditMode · Pruebas JS de dúo y mando · WebGL compilado.

### 0.47.1 · 24 de diciembre de 2026 · Enlaces compactos para el dúo

- Las invitaciones y respuestas se abrevian en el navegador sin enviar el enlace a un acortador. Conservan las rutas de conexión y admiten atributos WebRTC adicionales.
- El juego consulta una segunda dirección STUN de Google, espera hasta 12 segundos al buscar rutas y avisa si solo encuentra rutas locales. Se distinguen los enlaces incompletos de los fallos al conectar.
- Si las redes impiden el tráfico directo, este método sigue sin poder retransmitir la partida.

[Cambios del juego](https://github.com/RafaVIP/Vulpes-Portal-Knot/commit/377e269) · 116/116 pruebas EditMode · Pruebas JS de dúo y mando · WebGL compilado.

### 0.47.0 · 24 de diciembre de 2026 · Dúo en línea por invitación

- Los dos jugadores pueden conectar desde la misma build de GitHub Pages intercambiando una invitación y una respuesta. El anfitrión elige los personajes y puede continuar la partida de dúo guardada en su navegador.
- El invitado recibe el estado más reciente y el anfitrión combina las pulsaciones recibidas entre pasos de simulación. Se mantiene el acceso opcional al servidor local.

[Cambios del juego](https://github.com/RafaVIP/Vulpes-Portal-Knot/commit/9084276) · 116/116 pruebas EditMode · Pruebas JS de dúo y mando · WebGL compilado.

### 0.46.0 · 23 de diciembre de 2026 · Habilidades y HUD de Panda

- Los doce ataques y habilidades incorporan gestos de preparación, impulso y recuperación en partida y en las demostraciones del menú.
- Vulpes acompaña cada lanzamiento con la cola. Las manos se mantienen alineadas con los portales y el rayo.
- Panda muestra la pócima, el jade y los escudos de rubí bajo sus corazones. La cifra con signo + indica el jade en reserva.

[Cambios del juego](https://github.com/RafaVIP/Vulpes-Portal-Knot/commit/8e61571) · 114/114 pruebas EditMode · WebGL compilado.

### 0.45.0 · 23 de diciembre de 2026 · Movimiento de los protagonistas

- El ritmo de los pasos y el balanceo acompañan la velocidad de cada héroe. El cuerpo cambia de postura al subir y caer, y se flexiona según la intensidad del aterrizaje.
- La cola de Vulpes sigue la zancada y los cambios de dirección. La punta reacciona con un pequeño retraso al saltar, caer y frenar.

[Cambios del juego](https://github.com/RafaVIP/Vulpes-Portal-Knot/commit/1c5a516) · 108/108 pruebas EditMode · WebGL compilado.

### 0.44.1 · 23 de diciembre de 2026 · Reposo más sutil

- Los tres héroes respiran y se balancean más despacio, con gestos más pequeños.
- La cola de Vulpes se mueve independientemente de la mejilla y mantiene una separación visible en el menú y en partida.

[Cambios del juego](https://github.com/RafaVIP/Vulpes-Portal-Knot/commit/a5d48ba) · 105/105 pruebas EditMode · WebGL compilado.

### 0.44.0 · 23 de diciembre de 2026 · Animaciones de reposo

- Vulpes mueve la cola, las orejas y las manos. Las chispas violetas acompañan la cola y ambas manos en reposo y durante la carrera, el salto y el aterrizaje.
- Panda cambia el peso de un pie a otro y el Pingüino flexiona las aletas. Cada protagonista tiene su propio ritmo de respiración en el menú y en partida.

[Cambios del juego](https://github.com/RafaVIP/Vulpes-Portal-Knot/commit/fd860d7) · 104/104 pruebas EditMode · WebGL compilado.

### 0.43.0 · 23 de diciembre de 2026 · Nueva imagen de Vulpes

- Vulpes lleva una bufanda roja y engranajes dorados en la cola de fuego violeta. El menú, la selección de dúo, el retrato del HUD y la partida comparten el diseño.
- Nueve poses cubren la carrera, el salto, la caída y el aterrizaje. Las cuatro habilidades usan dieciséis fotogramas en total, compartidos entre la partida y las demostraciones del menú.
- Ajustamos el apoyo de los pies y el origen de los efectos de las manos para los portales y el láser.

[Cambios del juego](https://github.com/RafaVIP/Vulpes-Portal-Knot/commit/ed474ae) · 100/100 pruebas EditMode · WebGL compilado.

### 0.42.1 · 23 de diciembre de 2026 · Nombre de Messifer

- Corregimos el nombre de Messifer en la historia, la presentación del jefe, los objetivos del mapa y la barra de vida.

[Cambios del juego](https://github.com/RafaVIP/Vulpes-Portal-Knot/commit/8d4db3a) · 99/99 pruebas EditMode · WebGL compilado.

### 0.42.0 · 23 de diciembre de 2026 · Acceso directo a La última página

- En Explorar mapas, pulsa Nivel secreto o avanza una posición desde el nivel 10 con las flechas o LB/RB. Elige solitario o dúo para iniciar la persecución con los personajes seleccionados, sin guardar progreso.
- La campaña conserva el acceso a través del portal después de vencer a Messifer.

[Cambios del juego](https://github.com/RafaVIP/Vulpes-Portal-Knot/commit/6e0237b) · 99/99 pruebas EditMode · WebGL compilado.

### 0.41.0 · 23 de diciembre de 2026 · El Libro de los Nudos

- Messifer abre el portal con una nueva puesta en escena. Al llegar al altar, el héroe que termina la carrera recoge el libro y lo alza para celebrar. El cierre recuerda el vínculo entre los tres amigos.
- Las plataformas de la persecución se desplazan en ambos ejes y transportan al personaje. El suelo de los fosos y los laterales tienen púas. Las prensas de techo obligan a elegir el momento de pasar.
- Los faroles voladores marcan la trayectoria antes de lanzar una esfera que desciende y avanza a ras del suelo.

[Cambios del juego](https://github.com/RafaVIP/Vulpes-Portal-Knot/commit/46b74f2) · 98/98 pruebas EditMode · WebGL compilado.

### 0.40.0 · 23 de diciembre de 2026 · Tres zonas de persecución

- Dos portales dorados conectan las tres zonas y conservan el personaje elegido. Cada zona combina acciones de los tres héroes. Desaparecen los retratos de ayuda y las instrucciones inferiores.
- El morado marca las brechas para Vulpes, el verde las barreras de la Panda y el celeste los túneles y cortinas de fuego que el Pingüino puede atravesar deslizándose.
- El recorrido incorpora cinco tramos a distintas alturas con quince plataformas, algunas frágiles, sierras móviles y secuencias de deslizamientos. Los monstruos detectan al corredor más cercano, avisan antes de embestir y persiguen a su objetivo.

[Cambios del juego](https://github.com/RafaVIP/Vulpes-Portal-Knot/commit/1633c5d) · 96/96 pruebas EditMode · WebGL compilado.

### 0.39.0 · 23 de diciembre de 2026 · La última página

- Al vencer a Messifer en la catedral del nivel 10, entra en el portal iluminado para descubrir el desenlace. El punto de reinicio está al comienzo de la persecución.
- Corre a la derecha y evita el muro de fuego. Cambia de héroe con Tab en solitario o con el botón de cambio que indica la pantalla. En dúo cada jugador controla su propio personaje y ambos deben llegar al libro.
- Vulpes enlaza las dos orillas con la habilidad 2 cerca del borde. El Pingüino atraviesa los túneles con la habilidad 2 desde el suelo. La Panda rompe las puertas con la habilidad 1.
- Salta desde las plataformas frágiles antes de que caigan. Las marcas rojas anticipan las descargas de Messifer junto al altar.

[Cambios del juego](https://github.com/RafaVIP/Vulpes-Portal-Knot/commit/a8fac38) · 94/94 pruebas EditMode · WebGL compilado.

### 0.38.0 · 23 de diciembre de 2026 · El suelo de la catedral

- Al perder la mitad de la vida, Messifer anuncia el derrumbe del suelo. Quedan siete plataformas y el jefe acelera la persecución aérea. El suelo vuelve al vencerlo. Los tres jefes atacan más rápido y obligan a buscar altura con veneno, raíces o lava.
- La Panda gana una carga de tónico por baja. Al usar la botella consume todas, recupera medio corazón por carga y salta más alto durante tres segundos. El torbellino atrae horizontalmente a enemigos comunes.
- Cada dos bajas fuera de Berserker dan un escudo de jade al activar la habilidad. Los dos escudos rojos temporales se consumen primero. Berserker suma 0,5 de daño y su recarga de diez segundos empieza al terminar, incluidas las extensiones.
- El dash del Pingüino conserva la invulnerabilidad y deja de congelar. El muñeco de nieve congela durante dos segundos.

[Cambios del juego](https://github.com/RafaVIP/Vulpes-Portal-Knot/commit/c1a0eb2) · 89/89 pruebas EditMode · WebGL compilado.

### 0.37.0 · 23 de diciembre de 2026 · Persecución en la catedral

- Messifer alterna siete plataformas a tres alturas. Un sello dorado marca el aterrizaje. Mientras vuela es invulnerable y dispara hacia la posición que ocupaba cada jugador al despegar.
- Vulpes puede enlazar los pisos exteriores con portales. El Pingüino puede dirigir el dash hacia arriba o abajo. Panda salta más alto desde las marcas de jade.
- En solitario el jefe tiene 30 puntos de vida y cambia de posición al acumular 5 de daño. En dúo tiene 48 y se retira al acumular 8. También se mueve al terminar cada ciclo de ataque.
- Las ondas y la guadaña siguen la altura del combate. Se mantienen las dos oleadas de invocados antes de la fase final.

[Cambios del juego](https://github.com/RafaVIP/Vulpes-Portal-Knot/commit/d484923) · 85/85 pruebas EditMode · WebGL compilado.

### 0.35.0 · 23 de diciembre de 2026 · Médico de la Peste

- El Médico pasa de 12 a 18 puntos de vida. Con 8 o menos, prepara ataques y se recupera más rápido. Mantiene su daño, la duración de los impactos y la regeneración.
- Tras acumular 4 puntos de daño puede esquivar entre ataques si el jugador sigue cerca. Retrocede durante 0,32 s o cambia de altura junto al borde del puente. Deben pasar 3 s entre evasiones.

[Cambios del juego](https://github.com/RafaVIP/Vulpes-Portal-Knot/commit/0ec60dc) · 82/82 pruebas EditMode · WebGL compilado.

### 0.35.0 · 23 de diciembre de 2026 · Persecución y recuperación

- Cada jugador ejecuta una habilidad a la vez. Si se pulsan varias, se activa la primera disponible en orden de ranura. Las demás conservan su recarga.
- El Médico de la Peste atraviesa plataformas al perseguir al jugador más cercano, se recupera en 0,65 s y usa proyectiles cuando la onda no alcanza.
- Tras 6 s sin recibir daño, el enemigo herido recupera 1 punto y luego otro cada 2 s hasta su máximo. Desde la primera cura hasta el siguiente golpe, las esperas y la preparación de ataques duran un 20 % menos. El daño por golpe se mantiene.
- Para abrir el mapa se usa la tecla o el botón asignado. Pulsar el minimapa ya no lo abre.

[Habilidades y Médico](https://github.com/RafaVIP/Vulpes-Portal-Knot/commit/6e21d9b) · [Regeneración](https://github.com/RafaVIP/Vulpes-Portal-Knot/commit/5e9c54a) · [Minimapa](https://github.com/RafaVIP/Vulpes-Portal-Knot/commit/9b29648) · 78/78 pruebas EditMode · WebGL compilado.

### 0.34.0 · 23 de diciembre de 2026 · HUD y minimapa

- Las doce habilidades comparten iconos de 256 × 256 entre el menú y la partida. El [archivo vectorial editable](docs/game/HudIcons.svg) incluye los corazones llenos y vacíos y el escudo.
- El minimapa incorpora un borde graduado, referencias centrales y más contraste para plataformas y marcadores. Los círculos, rombos y retratos del HUD usan filtrado trilineal.
- Para GitHub Pages, el publicador divide los datos superiores a 90 MiB en partes de hasta 40 MiB y comprueba que al reunirlas se recupera el archivo original. El navegador las carga antes de iniciar Unity.

[Cambios del juego](https://github.com/RafaVIP/Vulpes-Portal-Knot/commit/c739b93) · 75/75 pruebas EditMode · WebGL compilado.

### 0.33.0 · 23 de diciembre de 2026 · La mano de Vulpes

- Apunta con el ratón o el stick derecho. Vulpes prepara la mano y lanza el portal hacia la izquierda, la derecha, arriba o abajo. La mira y el disparo parten de la palma. El láser definitivo conserva la puntería libre.
- El destello de la mano distingue el primer portal del segundo. La demostración del menú también incluye el gesto.

[Cambios del juego](https://github.com/RafaVIP/Vulpes-Portal-Knot/commit/df18a90) · 74/74 pruebas EditMode · WebGL probado en exploración individual con ratón, teclado y mando simulado.

### 0.32.0 · 23 de diciembre de 2026 · La página recuperada

- Toca los nodos para recogerlos. El hilo de la muñeca solo se extiende al activar la salida. Desaparecen el balanceo, el impulso, el desgaste y la derrota por separación en dúo.
- La salida apagada brilla en dorado cuando se puede activar. Acércate a pie para abrir el remolino azul. En dúo deben llegar ambos. El rojo anuncia la entrada a una arena. La bruma de la salida ya no causa daño.
- Vulpes coloca portales en superficies a 6 m como máximo. El disparo atraviesa enemigos sin herirlos. El láser final llega al borde de la cámara.
- Cada capítulo termina con una ilustración y un recuerdo. En exploración el libro indica que la página se ha visitado sin guardar progreso.

[Cambios del juego](https://github.com/RafaVIP/Vulpes-Portal-Knot/commit/e3f9d9f) · 69/69 pruebas EditMode · WebGL probado en exploración individual en los niveles 1, 4 y 10 con paso al nivel 5.

### 0.31.0 · 23 de diciembre de 2026 · Paisajes en movimiento

- El jardín tiene faroles de papel. Las norias del acueducto giran según el sentido de las cintas y los montacargas de la cantera transportan brasas.
- Los péndulos de las ruinas siguen el ritmo de las plataformas. En el valle flotan agujas de hielo y en el observatorio los astrolabios pierden luz cuando desaparecen los espejos.
- Los hongos del pozo liberan esporas. En la fractura, las rocas acompañan los rieles. Los estandartes del santuario ondean entre corrientes y los incensarios del abismo sueltan chispas.
- Las piezas se dibujan detrás del recorrido, sin colisiones. Las arenas de jefes y los sprints conservan su ambientación.

[Cambios del juego](https://github.com/RafaVIP/Vulpes-Portal-Knot/commit/33aa032) · 67/67 pruebas EditMode · Diez mapas revisados en exploración individual WebGL.

### 0.30.0 · 23 de diciembre de 2026 · El golpe del vínculo

- Los tres héroes llevan el hilo recogido en la muñeca. El ancla conserva el balanceo y el impulso.
- Tras reunir todos los nodos o vencer al jefe, acércate a la salida. El héroe prepara el puño, conecta el hilo y enciende el portal antes de entrar. En dúo deben acercarse ambos y el primer jugador da el golpe.
- Messifer camina hacia su objetivo al iniciar el combate y tras aterrizar. El paso coordina las botas, las rodillas, el torso, la túnica y los brazos.

[Cambios del juego](https://github.com/RafaVIP/Vulpes-Portal-Knot/commit/203ab0e) · 67/67 pruebas EditMode · WebGL probado en solitario en el nivel 10.

### 0.29.0 · 23 de diciembre de 2026 · El Libro de los Nudos

- La campaña recupera el color de diez páginas ilustradas y guarda el progreso local. Explorar mapas permite practicar por separado.
- En solitario, mantén Enter o LT para fijar el ancla, muévete para balancearte y suelta para impulsarte. En los niveles 4, 6 y 9, toca los rombos con el hilo extendido desde un lado. Cambia de héroe con Tab o LB. En exploración, activa el vuelo libre con V o LT + LB.
- El Médico envenena el hilo. Madremonte custodia la séptima página y puede bloquear una habilidad y hacer desaparecer plataformas temporalmente.
- Messifer enlaza dos oleadas de invocaciones y gira con su guadaña durante la embestida. El golpe cuesta dos corazones. Los tres héroes cierran el libro al restaurar el nudo.

[Cambios del juego](https://github.com/RafaVIP/Vulpes-Portal-Knot/commit/7744787) · 67/67 pruebas EditMode · WebGL probado en solitario. Quedan pendientes una partida completa de principio a fin y una sesión de dúo en red.

### 0.28.0 · 23 de diciembre de 2026 · Vuelo sobre el cráter

- Messifer cruza la catedral entre ataques, patrulla en vuelo durante las invocaciones y desciende tras la segunda oleada. Las alas baten a distinto ritmo según la maniobra. La cabeza sigue al jugador y el pelo y la túnica acompañan los giros.
- Ambos jefes tienen brazos más cortos y codos solapados. Las manos de Messifer emiten un aura blanca y rosada con filamentos rojos. Los reflejos de la lava siguen los cauces de la ilustración.

[Cambios del juego](https://github.com/RafaVIP/Vulpes-Portal-Knot/commit/3670e3b) · 64/64 pruebas EditMode · WebGL verificado con la panda en solitario. Se comprobó el paso al nivel 4, las dos oleadas y el cierre de campaña. Quedan por probar el dúo y los demás personajes.

### 0.27.0 · 23 de diciembre de 2026 · El aura de Messifer

- El Médico de la Peste y Messifer mueven hombros y codos durante la preparación, el lanzamiento y la recuperación. La guadaña y los hechizos siguen las manos. Se animan capas, pelo, plumas y alas.
- En la catedral, las campanas oscilan y se enrojecen antes de las ondas. La lava fluye y expulsa brasas bajo el altar.
- Al llegar al último tercio de vida, Messifer se eleva bajo un aura roja. Derrota dos oleadas de murciélagos y lobos para romper su protección y poder rematarlo.

[Cambios del juego](https://github.com/RafaVIP/Vulpes-Portal-Knot/commit/5d8d8d8) · 63/63 pruebas EditMode · WebGL verificado en solitario con la panda. Se comprobó el paso al nivel 4, las dos oleadas y la victoria final. Quedan por probar el dúo y los otros personajes en ambos encuentros.

### 0.26.0 · 23 de diciembre de 2026 · La noche del ruido

- El santuario del nivel 10 abre un portal a una catedral sobre el cráter de Monserrate. El grupo conserva sus personajes y tiene un punto de reaparición en la sala.
- Messifer sustituye al búho. Salta el estruendo, esquiva las grietas de azufre y evita su embestida. Al perder la mitad de la vida acelera el ritmo e invoca ondas desde ambas campanas. Aprovecha sus pausas para atacar.
- Al derrotarlo, cruza el portal dorado para sellar la montaña y concluir la campaña.

[Cambios del juego](https://github.com/RafaVIP/Vulpes-Portal-Knot/commit/bc9c74b) · 63/63 pruebas EditMode · WebGL verificado en exploración individual con la panda, desde la activación de los dos nodos hasta el final. Se comprobaron los cuatro ataques en varias partidas. Quedan por probar el dúo, la reaparición y los otros dos personajes en la catedral.

### 0.25.0 · 23 de diciembre de 2026 · Trampas de la cantera

- Dos plataformas permiten saltar sobre los pinchos alternos del puente. Los montacargas sueltan piedras cada 6,75 segundos con una señal previa. Al vencer al Médico cesan ambos peligros.
- Las banderas ondean, las cargas se balancean y el líquido bajo el puente forma corrientes y reflejos.

[Cambios del juego](https://github.com/RafaVIP/Vulpes-Portal-Knot/commit/5969c3f) · 61/61 pruebas EditMode · WebGL verificado en solitario con la panda. Se comprobó el salto, el aviso y la caída, la victoria y el paso al nivel 4. Quedan por probar el dúo y la congelación en navegador.

### 0.24.0 · 23 de diciembre de 2026 · Puente de cuarentena

- Tras activar los nodos del nivel 3, el santuario se tiñe de rojo y conduce al puente del Médico de la Peste. La cámara muestra toda la plataforma sobre el fondo volcánico.
- El combate tiene su propio punto de reaparición. Al vencer al Médico, el portal se ilumina y permite avanzar al nivel 4. El nivel 7 conserva su recorrido hasta que tenga jefe.

[Cambios del juego](https://github.com/RafaVIP/Vulpes-Portal-Knot/commit/137f7e8) · 60/60 pruebas EditMode · WebGL compilado y verificado en exploración individual con la panda desde los nodos hasta el nivel 4. Quedan por probar en navegador la reaparición y el dúo.

### 0.23.0 · 22 de diciembre de 2026 · Plataformas y escenarios

- Las plataformas de los niveles 2 a 10 pasan de 128 × 40 a 768 × 240, con biseles, juntas y patrones según el nivel. El primer nivel conserva su isla ilustrada con filtrado trilineal. Los frisos y las espinas también ganan resolución.
- Los diez fondos aprovechan mejor su encuadre y añaden luz ambiental. Se mejora el filtrado de la vegetación, el santuario y las partículas sin alterar las colisiones.

[Cambios del juego](https://github.com/RafaVIP/Vulpes-Portal-Knot/commit/e72c36f) · 60/60 pruebas EditMode · WebGL compilado.

### 0.22.1 · 22 de diciembre de 2026 · Animaciones de enemigos en pantalla completa

- Las seis hojas de animación usan filtrado trilineal, niveles de detalle y bordes transparentes corregidos.
- La onda del Médico de la Peste pasa de 192 a 768 píxeles por lado y su tajo de 112 a 512. Los demás cortes usan 320 × 320, los proyectiles 400 × 160 y la descarga eléctrica 1024 × 128. Se mantienen los tiempos y las colisiones.

[Cambios del juego](https://github.com/RafaVIP/Vulpes-Portal-Knot/commit/149d601) · 60/60 pruebas EditMode · WebGL compilado.

### 0.22.0 · 22 de diciembre de 2026 · Habilidades de los personajes

- Zorro · Barrido violeta, portales con destellos, espejo hexagonal y rayo de energía entrelazado.
- Panda · Filo de jade, destello al romper la botella, giro de dos arcos y brasas durante la furia.
- Pingüino · Estela del bloque de hielo, ráfagas al deslizarse, plumas al planear y cristales que giran en la ventisca.
- Los efectos usan texturas de hasta 1024 píxeles de ancho. El filtrado trilineal y los niveles de detalle suavizan los bordes en movimiento. Se conservan los tiempos, el daño y el alcance.

[Cambios del juego](https://github.com/RafaVIP/Vulpes-Portal-Knot/commit/491ee29) · 60/60 pruebas EditMode · WebGL compilado.

### 0.21.0 · 22 de diciembre de 2026 · Ataques enemigos

- El murciélago corta en magenta, el jabalí carga con un filo dentado y el lobo deja tres marcas de garra. El farol lanza fuego con una cola ondulante y la medusa descarga rayos violetas ramificados.
- El Médico de la Peste combina un tajo verde, tres proyectiles con estela y una onda expansiva dentada. Los efectos respetan el alcance y los tiempos originales y mantienen oculta la trayectoria durante la preparación.

[Cambios del juego](https://github.com/RafaVIP/Vulpes-Portal-Knot/commit/105923d) · 60/60 pruebas EditMode · WebGL compilado.

### 0.20.1 · 22 de diciembre de 2026 · Vida del Médico de la Peste

- La barra superior aparece si un jugador está a 8 m o menos del minijefe del nivel 3. Sustituye el indicador sobre su cabeza y desaparece al derrotarlo o al salir del alcance. En dúo se sitúa debajo del hilo.

[Cambios del juego](https://github.com/RafaVIP/Vulpes-Portal-Knot/commit/31fa465) · 60/60 pruebas EditMode · WebGL compilado. La prueba automática cubre proximidad, daño y derrota.

### 0.20.0 · 22 de diciembre de 2026 · Bestiario y Médico de la peste

- Los cinco enemigos tienen nuevas ilustraciones. El Jabalí volcánico sustituye al Ariete de jade y la Medusa abisal al Ojo astral.
- El Médico de la peste protege la plataforma final ampliada de Cantera del Pisotón. Tiene 12 puntos de vida y alterna una onda expansiva, tres proyectiles en abanico y un golpe de guadaña. Para abrir el portal hay que reunir los dos nodos y derrotarlo.

[Cambios del juego](https://github.com/RafaVIP/Vulpes-Portal-Knot/commit/99ce7b1) · 59/59 pruebas EditMode · WebGL compilado. Se verificó la aparición del minijefe en exploración individual. Las pruebas automatizadas cubren los ataques y la apertura del portal.

### 0.19.1 · 22 de diciembre de 2026 · Ataques enemigos

- Los enemigos ya no dibujan el destino ni la trayectoria mientras preparan un ataque. Se conservan la animación del enemigo, el sonido, los proyectiles, los rayos activos y los impactos.

[Cambios del juego](https://github.com/RafaVIP/Vulpes-Portal-Knot/commit/b90902b) · 57/57 pruebas EditMode · WebGL compilado.

### 0.19.0 · 22 de diciembre de 2026 · Teclado y ratón interactivos

- Al elegir una acción, la imagen ampliada resalta en dorado el control asignado y en verde el que está bajo el cursor. Haz clic en una tecla o botón para guardar el cambio. R4 y R5 representan los botones laterales. Esc cancela.
- Para asignar el clic izquierdo, selecciona el botón izquierdo dibujado en el ratón.

[Cambios del juego](https://github.com/RafaVIP/Vulpes-Portal-Knot/commit/74457cb) · 57/57 pruebas EditMode · WebGL compilado. En el navegador se cambió la habilidad 2 de la tecla 2 a E, después al botón derecho y finalmente se restauró con la imagen.

### 0.18.1 · 22 de diciembre de 2026 · Teclado y ratón

- La pestaña Teclado y ratón muestra ambos periféricos. Al seleccionar una acción, la ilustración se amplía y aparece la asignación actual.

[Cambios del juego](https://github.com/RafaVIP/Vulpes-Portal-Knot/commit/0a6fbf6) · 55/55 pruebas EditMode · WebGL compilado. Se revisaron ambas vistas y la cancelación con Esc en el navegador.

### 0.18.0 · 22 de diciembre de 2026 · Mando Xbox interactivo

- En Controles y opciones → Mando, selecciona una acción del jugador y pulsa el botón físico o haz clic en la ilustración. Los botones ocupados se intercambian. Menú o Esc cancela la selección.
- Cada jugador conserva su distribución en el navegador. Se mantienen los perfiles de salto con A y RB. La pausa, los sticks, la cruceta y la navegación del menú siguen fijos.

[Cambios del juego](https://github.com/RafaVIP/Vulpes-Portal-Knot/commit/5ac963b) · 54/54 pruebas EditMode · WebGL compilado · Prueba simulada de Xbox WebGL superada. Se verificó en el menú el intercambio de B y X del primer jugador sin alterar al segundo. No se probó un mando físico.

### 0.17.0 · 22 de diciembre de 2026 · Controles personalizables y HUD en pantalla completa

- En Controles y opciones → Teclado y ratón, pulsa una acción y elige una tecla o un botón del ratón. Esc cancela. Las asignaciones ocupadas se intercambian y las preferencias se guardan por navegador. Se pueden restaurar sin modificar Xbox.
- Se corrigió el centro de giro de los iconos al escalar la interfaz. En Ruinas del Umbral Móvil se comprobaron la botella, los corazones y los nodos en pantalla completa a 1920 × 1080.

[HUD](https://github.com/RafaVIP/Vulpes-Portal-Knot/commit/19221fe) · [Controles](https://github.com/RafaVIP/Vulpes-Portal-Knot/commit/b85924d) · 52/52 pruebas EditMode · WebGL compilado. Se probaron la tecla E y el botón derecho del ratón, la persistencia tras recargar y la restauración en el menú local.

### 0.16.2 · 22 de diciembre de 2026 · Publicación WebGL

- La build web se publica en una rama independiente. El empaquetado descomprime los archivos de Unity, identifica los recursos por contenido y excluye los registros y las pruebas.

[Automatización](https://github.com/RafaVIP/Vulpes-Portal-Knot/commit/0950581) · 46/46 pruebas EditMode · WebGL compilado. Se comprobó que repetir la misma build evita un segundo commit en la rama de publicación.

### 0.16.1 · 22 de diciembre de 2026 · Animación del Botellazo

- Panda saca la botella del cinturón y la levanta. A los 0,32 s se comprueba el alcance. Si acierta, saltan fragmentos y empieza el segundo de aturdimiento. Si falla, baja el brazo y guarda la botella intacta.
- La vista previa muestra primero un acierto y después un fallo.

[Cambios del juego](https://github.com/RafaVIP/Vulpes-Portal-Knot/commit/fd56f3e) · 46/46 pruebas EditMode · WebGL compilado. Se revisaron ambas variantes en el menú y se probó el alcance en el instante del golpe mediante una prueba automatizada.

### 0.16.0 · 22 de diciembre de 2026 · Botellazo de Panda

- La segunda habilidad de Panda rompe una botella sobre el enemigo más cercano que tenga delante, hasta 1,6 m. Interrumpe su ataque y lo aturde 1 s sin quitarle vida. El enemigo sigue bloqueando el paso, pero durante ese segundo no daña por contacto.
- La recarga dura 3 s incluso si falla. El menú incluye un icono de botella y una vista previa del golpe.

[Cambios del juego](https://github.com/RafaVIP/Vulpes-Portal-Knot/commit/1b8ee97) · 45/45 pruebas EditMode · WebGL compilado. Se verificó la vista previa en el navegador. El impacto y la duración se verificaron con pruebas automatizadas.

### 0.15.0 · 22 de diciembre de 2026 · Berserker encadenado

- Cada enemigo que Panda elimina durante Berserker suma 2 s al tiempo restante. Las bonificaciones se acumulan y el HUD muestra «+2 s». La duración inicial sigue siendo de 5 s.

[Cambios del juego](https://github.com/RafaVIP/Vulpes-Portal-Knot/commit/eef15fe) · 43/43 pruebas EditMode · WebGL compilado. Se verificó la bonificación con la espada en exploración individual. Las pruebas cubren bajas consecutivas y del compañero. No se jugó en dúo ni en línea.

### 0.14.1 · 22 de diciembre de 2026 · Portales consecutivos

- Vulpes puede colocar los dos portales seguidos. La recarga de 2 s empieza cuando se coloca el segundo. Cruzar renueva la protección del hilo sin reiniciar la recarga. Al abrir un par nuevo se retira la salida anterior.

[Cambios del juego](https://github.com/RafaVIP/Vulpes-Portal-Knot/commit/03c9731) · 41/41 pruebas EditMode · WebGL compilado. En exploración individual se comprobó la colocación consecutiva, un disparo fallido y la continuidad del contador durante el cruce. No se probó en dúo ni en línea.

### 0.14.0 · 22 de diciembre de 2026 · Esquiva y salto alado

- Estela gélida atraviesa enemigos sin daño por contacto en ninguno de los dos sentidos durante 0,2 s. Mantener la dirección añade 0,16 s de inercia decreciente sin prolongar la inmunidad. Soltar o invertir la dirección cancela ese impulso adicional.
- En N6, Salto alado sustituye a Rebote. Activa la tercera habilidad en el aire para saltar de nuevo y dirigir el vuelo lento durante 1 s. La recarga dura 4 s desde la activación.

[Cambios del juego](https://github.com/RafaVIP/Vulpes-Portal-Knot/commit/5f38764) · 40/40 pruebas EditMode · WebGL compilado. Se comprobó en exploración individual el cruce de un ariete, el segundo salto, el vuelo y el aterrizaje. No se probó en dúo ni en línea.

### 0.13.1 · 22 de diciembre de 2026 · Movimiento de Pingüino

- La marcha de Pingüino baja de 6,3 a 3,15 m/s. Estela gélida recarga en 0,5 s y conserva los 3 m en 0,2 s.

[Cambios del juego](https://github.com/RafaVIP/Vulpes-Portal-Knot/commit/3c49372) · 38/38 pruebas EditMode · WebGL compilado. Se verificaron la ficha y dos impulsos consecutivos en direcciones opuestas en exploración individual. No se probó la campaña completa, el dúo ni el modo en línea.

### 0.13.0 · 22 de diciembre de 2026 · Berserker de Panda

- Torbellino floral sustituye a Pulso de bambú en N6. En N8, Panda se rasca la nariz durante 0,6 s y activa Berserker. Durante 5 s se vuelve roja, corre un 50 % más rápido, inflige daño doble y es inmune a golpes. Recarga de 10 s desde la activación.
- El HUD indica el tiempo restante. Se pueden combinar la espada y el torbellino con Berserker.

[Cambios del juego](https://github.com/RafaVIP/Vulpes-Portal-Knot/commit/3fd8e67) · 37/37 pruebas EditMode · WebGL compilado. Se comprobaron las vistas previas, ambos ataques durante la furia y la vuelta al estado normal en exploración individual. No se probó en dúo ni en línea.

### 0.12.0 · 22 de diciembre de 2026 · Deslizamiento de panza

- En Estela gélida, Pingüino se lanza, desliza la panza por el suelo y se apoya en las aletas para levantarse. El movimiento conserva los 3 m en 0,2 s. La vista previa reproduce las cuatro poses a menor velocidad.

[Cambios del juego](https://github.com/RafaVIP/Vulpes-Portal-Knot/commit/5a17e1a) · 36/36 pruebas EditMode · WebGL compilado. Se comprobó la vista previa y el deslizamiento en ambas direcciones en exploración individual. No se probó en dúo ni en línea.

### 0.11.1 · 22 de diciembre de 2026 · Postura de Vulpes

- Vulpes se agacha al activar Portal espejo con la misma pose de la vista previa. Al terminar el escudo recupera la animación habitual. La colisión sigue igual.

[Cambios del juego](https://github.com/RafaVIP/Vulpes-Portal-Knot/commit/9091ae2) · 36/36 pruebas EditMode · WebGL compilado. Se verificó la postura durante el rebote y al terminar la cúpula en N3 en solitario. No se probó en dúo ni en línea.

### 0.11.0 · 22 de diciembre de 2026 · Portal espejo

- La tercera habilidad de Vulpes despliega una cúpula hexagonal. El proyectil cambia de naranja a turquesa, deja una estela de vuelta y destella al impactar. La vista previa muestra el disparo de un farol y el rebote.

[Cambios del juego](https://github.com/RafaVIP/Vulpes-Portal-Knot/commit/63208c2) · 36/36 pruebas EditMode · WebGL compilado. Se comprobó la demostración y una devolución letal contra un farol de N3 en exploración individual. No se probó el rebote del jefe ni el modo en línea.

### 0.10.0 · 22 de diciembre de 2026 · Guía de controles y muñeco de nieve

- Controles y opciones comparte los gráficos de teclado y mando con la pausa. Muestra la selección de Solitario o Dúo y permite ajustar el salto y la asignación de mandos.
- El muñeco de nieve del pingüino tiene una cara blanca con sonrisa «:v» en el icono, la demostración y el ataque.

[Cambios del juego](https://github.com/RafaVIP/Vulpes-Portal-Knot/commit/33a730b) · 36/36 pruebas EditMode · WebGL compilado. Se comprobaron ambos modos en el menú, el cambio de dispositivo, el salto de P1 y la congelación en exploración. Se usó un mando simulado. No se probó en línea.

### 0.9.0 · 22 de diciembre de 2026 · Selección de dúo

- Al cambiar entre Dúo y Solitario, la ilustración, los retratos y las habilidades muestran la selección de cada modo. En Dúo, pulsa el nombre de P1 o P2 y después un retrato. Con mando, usa LB/RB y X/Y.
- Una calavera identifica el peligro 10/10 en la selección de mapas, el HUD y la pausa.

[Cambios del juego](https://github.com/RafaVIP/Vulpes-Portal-Knot/commit/fcc40df) · 36/36 pruebas EditMode · WebGL compilado. Se verificaron los cambios de modo, el intercambio de personajes y el indicador de N10 en navegador con ratón, teclado y mando simulado. No se probó con mando físico ni en línea.

### 0.8.0 · 22 de diciembre de 2026 · Campaña individual y guía visual

- Desliza la barra del menú o usa izquierda y derecha sobre Jugar. Cada campaña tiene su propio guardado. En solitario, Tab o LB cambia de héroe, incluso durante el combate final.
- Las habilidades se desbloquean en N1, N3, N6 y N8. El vuelo y los viajes desde el mapa quedan disponibles en la exploración individual.
- Diez caras indican el peligro en la selección de mapas, durante la partida y en pausa. La guía de pausa muestra el teclado o el mando según la última entrada y respeta el perfil de salto de cada jugador.

[Cambios del juego](https://github.com/RafaVIP/Vulpes-Portal-Knot/commit/3b4aa0c) · 36/36 pruebas EditMode · WebGL compilado. Se verificaron el selector, el guardado y la reanudación individual, las caras y la guía de pausa con teclado y mando simulado. No se recorrió la campaña completa ni se probó el modo en línea o un mando físico.

### 0.7.0 · 22 de diciembre de 2026 · Dash y dificultad

- Pingüino camina a 6,3 m/s. Estela Gélida desplaza 3 m en 0,2 s a 15 m/s y recarga en 1,2 s. Las fichas usan corazones y barras continuas.
- Los enemigos tienen de 1 a 4 puntos de vida según el nivel, con un punto extra para arietes y lobos. La velocidad aumenta un 5 % de la base por nivel. Desde N6 los impactos quitan dos corazones.
- Hay una cura por cada diez enemigos iniciales completos. N1–4 tienen cero, N5–8 una y N9–10 dos.

[Cambios del juego](https://github.com/RafaVIP/Vulpes-Portal-Knot/commit/09f20a3) · 34/34 pruebas EditMode · WebGL compilado. Se verificaron las fichas, el dash y dos curas para 22 enemigos en N10. No se probó la campaña completa ni el modo en línea.

### 0.6.0 · 22 de diciembre de 2026 · Estadísticas de personajes

- El botón Estadísticas compara salud, velocidad, daño básico, impulso de salto y alcance con barras de diez segmentos.
- Vulpes corre a 7,2 m/s, Panda inflige 2 puntos por golpe básico y Pingüino salta con 11 m/s de impulso y alcanza 12,22 m con su proyectil.

[Cambios del juego](https://github.com/RafaVIP/Vulpes-Portal-Knot/commit/2b53820) · 31/31 pruebas EditMode · WebGL compilado. Se verificaron las tres fichas en el navegador. Falta evaluar el equilibrio en los diez niveles.

### 0.5.0 · 22 de diciembre de 2026 · Portales, corazones y contacto

- El primer cruce consume ambos portales y reinicia la recarga de dos segundos. Viajar desde el mapa ya no dispara un portal.
- Los corazones curan una vida al personaje herido que los toca, incluso en combate. Con salud completa se conservan y no otorgan escudo.
- Los enemigos vivos bloquean el paso y causan daño por contacto. Se conservan el pisotón y las protecciones temporales.

[Cambios del juego](https://github.com/RafaVIP/Vulpes-Portal-Knot/commit/7a029e8) · 28/28 pruebas EditMode · WebGL compilado. Se verificaron en solitario el cruce, el daño, la recogida y el viaje desde el mapa. No se probó en línea.

### 0.4.0 · 22 de diciembre de 2026 · Objetivo y portal de salida

- El nombre y los rombos de progreso aparecen arriba a la izquierda sobre un fondo translúcido. Un aviso de cinco segundos explica el objetivo al entrar al nivel.
- La salida exige todos los nodos en solitario y en pareja. Los marcadores y el resplandor reflejan su estado. Las rutas de bonificación conservan su salida propia.

[Cambios del juego](https://github.com/RafaVIP/Vulpes-Portal-Knot/commit/e834882) · 21/21 pruebas EditMode · WebGL compilado. En exploración individual se verificó el bloqueo con 0/2 y 1/2 y el paso al nivel 2 con 2/2. No se probó en línea.

### 0.3.1 · 22 de diciembre de 2026 · Esquinas de la interfaz

- Se retiró la barra inferior de instrucciones. Los retratos y las habilidades bajaron a las esquinas. Los corazones y el escudo ocupan los extremos del espacio que dejó la barra.
- En pareja, el nombre del nivel queda sobre la salud del segundo jugador.

[Cambios del juego](https://github.com/RafaVIP/Vulpes-Portal-Knot/commit/2a1ee70) · 19/19 pruebas EditMode · WebGL compilado. Se comprobó la distribución en pareja sin escudo activo.

### 0.3.0 · 22 de diciembre de 2026 · Interfaz de partida

- Los corazones aparecen debajo de las habilidades. El escudo compartido se muestra junto a los corazones mientras está activo.
- Los retratos ya no llevan etiquetas P1 ni P2. En pareja, el primer jugador ocupa la izquierda y el segundo la derecha.
- El nombre del nivel y los rombos de progreso se agrupan en la esquina inferior derecha.
- El minimapa es circular, semitransparente y sin texto. Se puede abrir con un clic, con M o con el botón Vista.

- Se incorporó el historial de versiones al README.

[Cambios del juego](https://github.com/RafaVIP/Vulpes-Portal-Knot/commit/d0b5d9e) · 19/19 pruebas EditMode · WebGL compilado. Se verificaron ambos modos locales, la apertura del minimapa y la aparición del escudo. No se probó la sesión en línea.

### 0.2.0 · 22 de diciembre de 2026 · Salud por personaje

- Vulpes y Pingüino tienen tres corazones y Panda tiene cinco. Cada golpe sin protección resta un corazón al personaje afectado.
- Aterrizar desde una altura ya no causa daño. Caer al vacío sigue reiniciando el intento.
- El botón de pausa se redujo a un icono.

[Cambios en GitHub](https://github.com/RafaVIP/Vulpes-Portal-Knot/commit/8d622aa) · 19/19 pruebas EditMode · WebGL compilado.

### 0.1.0 · 22 de diciembre de 2026 · Windows y mandos Xbox

- Se habilitaron las pruebas y la compilación con Git Bash en Windows.
- Se añadieron dos perfiles de botones, asignación de mandos por jugador y una [página de diagnóstico](./unity-project/Tests/xbox.html).

[Cambios en GitHub](https://github.com/RafaVIP/Vulpes-Portal-Knot/compare/5458a75...7d55bb6) · Commits `07777c9` y `7d55bb6` · 15/15 pruebas EditMode · Prueba del mando simulado superada · WebGL compilado.

### Desarrollo previo · 21 y 22 de diciembre de 2026

El [historial hasta 5458a75](https://github.com/RafaVIP/Vulpes-Portal-Knot/commits/5458a75/) incluye la estructura del servidor, el prototipo cooperativo, diez rutas, personajes, habilidades, portales, controles y documentación. El registro local no permite reconstruir cómo se agruparon esos commits en pushes.

## Cómo registrar el siguiente push

1. Revisar `git status` y sincronizar la rama con `git pull --rebase` cuando corresponda.
2. Para cambios del juego, ejecutar `./scripts/unity-cli.sh editmode` y compilar con `./scripts/unity-cli.sh webgl` desde el rol A6. Verificar el resultado de ambos pasos.
3. Crear el commit de código. Antes del push, añadir arriba una entrada con versión, fecha, cambios, enlace al commit o comparación y resultados de validación. Indicar qué quedó sin probar.
4. Incluir la actualización del README en el mismo push y comprobar que `HEAD` coincide con `origin/main`. Para cambios solo de documentación, indicar que la compilación no aplica.

Incrementar el último número para correcciones, el segundo para nuevas funciones y el primero para cambios incompatibles. Evitar incluir compilaciones, cachés o registros de Unity en Git.
