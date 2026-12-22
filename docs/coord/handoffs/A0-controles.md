# Controles, portales y transiciones

## Mando

WebGL consulta los dos primeros mandos conectados mediante la API Gamepad del navegador. La asignación presupone el orden estándar de botones. En el editor se usa Unity Input System. La presentación cambia con el último dispositivo utilizado. En pareja local, el primer mando controla P1 y el segundo P2.

| Acción | Mando | Teclado o ratón |
|---|---|---|
| Moverse | Stick izquierdo o cruceta | Flechas / WASD |
| Saltar | Impulso hacia arriba o R1 | Espacio / F |
| Apuntar | Stick derecho | Ratón o dirección de movimiento |
| Portales de Vulpes | Triángulo o RT | 2 / J, clic o Q / T |
| Habilidades en orden | Círculo, triángulo, cuadrado, cruz | 1–4 / H, J, K, L |
| Confirmar en el altar | L1 | Intro / G |
| Pausar o reanudar | Start | Esc |
| Mapa | Select | M |
| Cambiar de héroe en solitario | L1 | Tab |
| Volar en solitario | L2 | V |

En menús, navega con la cruceta o el stick izquierdo, acepta con cruz y vuelve con círculo. En selección de pareja L1 y R1 eligen jugador. Cuadrado y triángulo cambian de personaje. El stick derecho consulta habilidades. Mantén la dirección y pulsa cruz para ver la animación. Con ratón, pulsa un icono. En pareja, elige antes P1 o P2. El compañero sigue visible y la prueba no consume recargas. En exploración L1 y R1 cambian de nivel. En el mapa individual, mueve el stick para recorrer las plataformas y confirma con cruz. Para introducir un código de sala, cuadrado y triángulo recorren el alfabeto, R2 añade y L2 borra. La edición de la dirección del servidor usa teclado.

## Ataques y técnicas finales

La primera ranura se activa con círculo, 1 o H. La cuarta se activa con cruz, 4 o L. Se desbloquea en el nivel 8 de la campaña y está disponible desde el inicio en exploración individual.

| Personaje | Primera habilidad | Cuarta habilidad |
|---|---|---|
| Vulpes | Coletazo astral alrededor del zorro | Carga de 0,76 s entre las palmas, seguida de un rayo de 12 m que atraviesa enemigos |
| Panda | Tajo frontal con una espada de bambú | Bebe de una jarra sin alcohol antes de girar y golpear a los enemigos cercanos |
| Pingüino | Lanza un bloque de hielo al primer enemigo en su trayectoria | Lanza un muñeco de nieve que congela los peligros, enemigos y mecanismos durante un segundo sin detener a los jugadores |

El láser y el torbellino pueden alcanzar a varios enemigos en un lanzamiento. Cada objetivo recibe el daño una sola vez por lanzamiento. Los portales gemelos ocupan la segunda ranura de Vulpes, disponible en campaña desde N3 y desde el inicio en exploración individual.

## Portales gemelos

El orbe muestra la dirección del disparo. La marca roja indica un enemigo. Un impacto directo le resta un punto. En una superficie se alternan las bocas azul y naranja. Los disparos posteriores sustituyen la más antigua. Para cruzar, coloca una a distancia y otra bajo los pies. Puedes volver después de salir del área de recepción y entrar de nuevo. Cada disparo inicia dos segundos de recarga compartida entre todos los controles. Durante la recarga el hilo se ilumina en turquesa, se suspende el límite de 12 m y la bruma deja de desgastarlo. Los golpes y las caídas siguen siendo peligrosos. Cruzar no resta integridad ni reinicia la recarga. Reuníos antes de que termine la protección. Fuera de esa ventana se bloquea un cruce que rompería el hilo. Las plataformas móviles arrastran las bocas. El vuelo ignora el cruce.

## Vida y santuario

La exploración a pie tiene vida. Volar permite inspeccionar la ruta sin daño de combate. El santuario requiere entrar a pie en solitario, o reunir los nodos y llegar juntos en campaña. Tras el nivel 10 la exploración vuelve al primero. En campaña sigue vigente el combate final. La muerte devuelve al inicio o al último arco activado. En el sprint se vuelve al mapa exterior. La partida en línea comparte la vida, el apuntado de Vulpes, ambos portales y las transiciones desde el anfitrión. Ambos clientes deben utilizar la misma versión.
