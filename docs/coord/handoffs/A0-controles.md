# Controles, portales y transiciones

## Mando

WebGL consulta los dos primeros mandos conectados mediante la API Gamepad del navegador. La asignación presupone el orden estándar de botones. En el editor se usa Unity Input System. La presentación cambia con el último dispositivo utilizado. En pareja local, el primer mando controla P1 y el segundo P2.

| Acción | Mando | Teclado o ratón |
|---|---|---|
| Moverse | Stick izquierdo o cruceta | Flechas / WASD |
| Saltar | Impulso hacia arriba o R1 | Espacio / F |
| Apuntar | Stick derecho | Ratón o dirección de movimiento |
| Disparar con Vulpes | RT o círculo | Clic o habilidad 1 / H |
| Habilidades en orden | Círculo, triángulo, cuadrado, cruz | 1–4 / H, J, K, L |
| Confirmar en el altar | L1 | Intro / G |
| Pausar o reanudar | Start | Esc |
| Mapa | Select | M |
| Cambiar de héroe en solitario | L1 | Tab |
| Volar en solitario | L2 | V |

En menús, navega con la cruceta o el stick izquierdo, acepta con cruz y vuelve con círculo. En selección de pareja L1 y R1 eligen jugador. Cuadrado y triángulo cambian de personaje. El stick derecho consulta habilidades. En exploración L1 y R1 cambian de nivel. En el mapa individual, mueve el stick para recorrer las plataformas y confirma con cruz. Para introducir un código de sala, cuadrado y triángulo recorren el alfabeto, R2 añade y L2 borra. La edición de la dirección del servidor usa teclado.

## Portales gemelos

El orbe muestra la dirección del disparo. La marca roja indica un enemigo. Un impacto directo le resta un punto. En una superficie se alternan las bocas azul y naranja. Los disparos posteriores sustituyen la más antigua. Para cruzar, coloca una a distancia y otra bajo los pies. Puedes volver después de salir del área de recepción y entrar de nuevo. El salto es instantáneo y se cancela si rompería el hilo. Las plataformas móviles arrastran las bocas. El vuelo ignora el cruce. La cuarta habilidad y las fases de Messifer conservan su desplazamiento especial.

## Vida y santuario

La exploración a pie tiene vida. Volar permite inspeccionar la ruta sin daño de combate. El santuario requiere entrar a pie en solitario, o reunir los nodos y llegar juntos en campaña. Tras el nivel 10 la exploración vuelve al primero. En campaña sigue vigente el combate final. La muerte devuelve al inicio o al último arco activado. En el sprint se vuelve al mapa exterior. La partida en línea comparte la vida, el apuntado de Vulpes, ambos portales y las transiciones desde el anfitrión. Ambos clientes deben utilizar la misma versión.
