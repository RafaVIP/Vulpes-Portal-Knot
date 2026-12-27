# Knot · Atlas del bestiario

Abre [index.html](index.html) en un navegador desde una copia completa del repositorio. Funciona sin servidor y sin Unity. La vista lee las ilustraciones de [la lámina](../Gemini_Generated_Image_bad02c4357bfea35.jpeg) y los fondos y héroes de [Resources](../../unity-project/Assets/Resources).

- Abre [las 16 correcciones](index.html?revision=1#2) o pulsa «Cambios». Las flechas recorren solo esa selección. Pulsa otra vez el botón para volver a la navegación completa. En la ficha 12, «Cambiar lado» mueve al objetivo y orienta el martillazo hacia él.
- En el índice puedes buscar por criatura, familia o ataque. Las flechas cambian de ficha. Cada entrada tiene un enlace propio, por ejemplo `index.html#41` para el Prisma Centinela.
- Pulsa Espacio para pausar o reproducir. Selecciona una fase para detenerte en su punto medio. Arrastra el cursor de tiempo o elige una velocidad entre 0,25× y 1,5×.
- «En detalle» sigue a la criatura. «Ver combate» permite estudiar el alcance del ataque. El selector de fondo permite comparar las siluetas en diez escenarios principales y dos salas especiales. La opción «Guía» sigue el archivo especificado para la familia.
- «Dúo» añade a la panda, el hilo y la respuesta correspondiente de la guía. Las esquivas son ejemplos de escala y movimiento. Los consejos describen las respuestas propuestas en el documento, incluidas acciones aún sujetas a revisión.

Las familias se presentan en el orden de la [guía del bestiario](../readme_del_bestiario_y_gu_a_de_animaci_n_de_ataques.md). El número de familia es independiente del número del nivel. Las figuras se animan a partir de la lámina, con articulaciones, armas, trayectorias y efectos dibujados en Canvas. El suelo de demostración es una sección de prueba. Los tiempos, alcances y poses son propuestas visuales. La simulación de daño, las colisiones, la IA y los controladores de Unity quedan fuera de este estudio.

Los ajustes de la revisión se encuentran en `attacks.js` y `motion.js`. Se conservan las fichas originales en `data.js`. La Veleta solo empuja. El Escudero carga y después da un espadazo en el sitio. Los efectos de impacto y las armas se calculan desde el tiempo del visor para que se puedan examinar también al retroceder.

## Mantenimiento

Para regenerar la tabla tras editar el Markdown, usa Node con `jpeg-js` 0.4.4 disponible y ejecuta `node catalog.cjs`. Los rectángulos de la lámina y las articulaciones de `motion.js` dependen del orden de las filas. Si se cambia el orden, revisa ambos antes de regenerar. El visor ya incluye la tabla generada.

Desde esta carpeta, con Node y Playwright con Chromium disponibles, puedes ejecutar lo siguiente. El vídeo requiere también FFmpeg. Si Chromium está en otra ubicación, define `CHROME_BIN`. Para los archivos de salida elige rutas nuevas fuera del repositorio.

```sh
node check.cjs
node portable.cjs /tmp/Bestiario.html
node check.cjs /tmp/Bestiario.html
node reel.cjs /tmp/Bestiario.mp4
node reel.cjs /tmp/Cambios.mp4 --revision
```

La versión portátil incluye las referencias. Con `--revision` se exportan únicamente los 16 ataques revisados, con cuatro segundos por criatura. El vídeo completo dedica cuatro segundos a cada familia y normaliza el tiempo de sus cuatro ataques para compararlos. Consulta el visor para ver cada duración individual.

## Poses de combate en Unity

Con ImageMagick 7 y las dependencias anteriores, ejecuta `node unity.cjs /tmp/knotbake`. Cada lámina PNG transparente contiene 40 celdas de 160 px, con 12 poses de anticipación, 18 de ataque y 10 de recuperación. El pivote está a 80 px del borde izquierdo y 70 px de la base. El origen de los identificadores es cero. Copia solo las láminas `F{id}.bytes` revisadas a `Assets/Resources/Bestiary` y el JSON correspondiente como `F{id}Info.json`, preservando los archivos meta. El campo `creatures` en cada plan asocia esas fichas a los apoyos de `nests` por orden.

La simulación del anfitrión gobierna la posición, el sentido, los tiempos y el contacto. Los proyectiles y los efectos de área se dibujan desde esa geometría. Cada sala libera sus láminas al salir.
