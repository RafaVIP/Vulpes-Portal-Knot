# Atlas de campaña

Cada lámina enlaza su plano en metros. El origen de los planos es la esquina inferior izquierda. Q contiene centro horizontal, altura transitable, anchura y tipo de apoyo. P marca el recorrido o los hitos, con el inicio primero y la salida al final.

## [N01 · El santuario de las raíces](N01.json)

![N01](N01.jpg)

## [N02 · Los molinos del acueducto](N02.json)

![N02](N02.jpg)

## [N03 · Las entrañas de la fundición](N03.json)

![N03](N03.jpg)

## [N04 · El palacio de las horas](N04.json)

![N04](N04.jpg)

## [N05 · Las dos aguas del glaciar](N05.json)

![N05](N05.jpg)

## [N06 · Las cúpulas del espejo](N06.json)

![N06](N06.jpg)

## [N07 · Los tres claros de la Madremonte](N07.json)

![N07](N07.jpg)

## [N08 · El archipiélago del trueno](N08.json)

![N08](N08.jpg)

## [N09 · El telar de los cuatro vientos](N09.json)

![N09](N09.jpg)

## [N10 · El eclipse de los dos sellos](N10.json)

![N10](N10.jpg)

## Fuentes

Se conservan las últimas versiones de cada diseño. N01–03 provienen del Atlas II, N04 del III y N05–10 del IV decorado. Los tres pintores son patio.js, palacio.js y paint.js. Las texturas están en [Resources](../../unity-project/Assets/Resources), incluidas las seis hojas de [decoración](../../unity-project/Assets/Resources/Decor). Cada fila de bounds relaciona el índice en catalog.json con el recorte de su hoja, de veinte piezas cada una.

Desde esta carpeta, con Node y Playwright disponibles, ejecuta `node render.cjs` para regenerar las diez vistas. Playwright usa su Chromium o la ruta indicada en CHROME_BIN. El juego no necesita Node para ejecutarse.

## Capas para Unity

Con el mismo entorno, `node export.cjs 1` vuelve a generar N01. Sin argumentos procesa los diez niveles. Cada carpeta de Resources/Atlas incluye el plano local, las teselas JPEG y las piezas PNG independientes como TextAsset. Los archivos .bytes son texturas comprimidas. Los originales y las fuentes de dibujo se conservan para futuras iteraciones. El exportador usa coordenadas en metros y el runtime traslada el punto de inicio del plano al origen de la simulación.
