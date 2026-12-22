# Decisiones de A0 · primera implementación

[Diseño original](../game/master-spec.txt) · [HTTP](../../signaling-server/readme.md) · [Contrato Unity](contracts/interfaces.md)

B2–B6 quedan decididos para el prototipo. Los valores de ajuste y rutas son decisiones de A0 sujetas a pruebas. B1 conserva una dependencia técnica para certificar la reconexión. Registrar evidencia por ID en handoffs/.

## B1 · Continuar con el mismo código

HTTP §§3–4 no documenta cómo sustituir offer. A5 probará una oferta de sesión dentro de los metadatos opcionales de save según el contrato Unity. A6 debe cerrar ambas pestañas, reabrir con el código original, comprobar dos reanudaciones consecutivas y verificar que solo se usa la oferta vigente. Si GET no conserva save activo o falla el ciclo, detener la negociación, conservar copia del progreso y documentar el resultado. No declarar aprobada la reconexión ni cambiar el servidor.

## B2 · Dos plazas y tres personajes

N1 enseña Vulpes y Panda. Desde N2, entre niveles o en altar, Pingüino puede reemplazar a cualquiera sin duplicados. Ambos confirman el cambio. Antes de una ruta obligatoria que exija un personaje, ofrecer altar accesible e indicar el kit requerido. El cambio conserva ranuras y cooldowns por plaza. En N5 los rebotes son de trampolines de hielo, Rebote de Escarcha sigue en N6.

En N10 hay altar seguro antes del jefe y entre fases. Guardia usa Vulpes y Panda. En Falla, Vulpes fija el portal corto al riel y el primer pulso abre un altar protegido. El portal permanece anclado al intercambiar Vulpes por Pingüino. Estela Gélida estabiliza la pista y Slam Ancla detiene el riel. El altar regresa antes de Colapso para recuperar a Vulpes. Pausar ataques durante el intercambio. A3 verifica la secuencia con dos mandos y reinicio desde cada transición.

## B3 · Valores iniciales editables

- P1 usa flechas, Espacio y 1–4. P2 usa WASD, F y H/J/K/L. Mando con sticks izquierdo/derecho, R1 para salto y botones del GDD §3 para ranuras. Mira inicial según última dirección, zona muerta 0,18, buffer 120 ms y margen de salto tras abandonar suelo de 90 ms.
- Velocidad 6 unidades/s, salto 10 unidades/s, gravedad 24 unidades/s² hacia abajo. Cooldowns por ranura de 0,5 / 1,2 / 2 / 4 s. A2 expone parámetros en ScriptableObjects.
- Radio de 12 unidades. Tensión desde 8, alerta desde 10, ruptura estrictamente por encima de 12 o al agotar 100 puntos de integridad. Portal limitado al radio y a glifos. Snap de Inercia cuesta 4 por repetición dentro de 2 s, choque normal contra superficie a ≥10 unidades/s cuesta 8, borde cortante 12 por contacto con margen de 0,5 s, bruma 6/s solo en contacto. Remanso recupera 15/s, fragmento 20 y santuario llena hasta 100.
- A6 verifica 12 frente a 12,01, un minuto inmóvil sin desgaste y acciones simultáneas de ambos jugadores.

## B4 · Guardado en puntos seguros

Crear instantánea al entrar al nivel, al activar arco habilitado y al completar nivel (entrada del siguiente o campaña terminada). Guardar y salir usa la última instantánea confirmada y muestra el destino antes de aceptar. Sin arcos habilitados se vuelve al inicio. En combate se descartan avances posteriores al punto seguro. En bonus se conserva el exterior en memoria para la salida normal o fallo. Guardar y salir desde bonus vuelve al último punto seguro exterior. Premios y nodos se restauran juntos desde la misma captura para evitar duplicación. Reiniciar temporizadores transitorios, entradas y escala de tiempo a 1 al volver. A6 prueba ambos modos de fallo, bonus y jefe.

## B5 · Cooperación remota

P1 simula a 60 Hz, P2 envía entrada a 60 Hz y recibe estado a 20 Hz. Objetivo inicial de prueba con RTT de 120 ms y variación de 20 ms. A6 comprueba acciones únicas y pausa coordinada al desconectar según el contrato. El cooperativo local funciona sin conexión.

## B6 · Rutas y puertas

Cada nodo queda activo al abandonar su rama. El santuario exige todos los nodos indicados. A1 convierte cada fila en ficha con retorno al cruce y A3 comprueba que un portal corto no evite la puerta.

| Nivel | Nodos | Recorrido obligatorio y desvíos |
|---|---:|---|
| N1 | 2 | Bifurcación entre puente de portales y pendiente de bloques. Reunión en el arco de salida. |
| N2 | 2 | Altar central, túnel bajo y terraza de relevos. Primer escudo en el atajo. |
| N3 | 2 | Primer checkpoint antes del cruce de rieles y pozo de pogo. |
| N4 | 3 | Plaza del Péndulo conecta mirador norte, remanso sur y caverna de ángulos con un nodo cada uno. Bonus de 35 s bajo la plaza. Pasillo de fricción hacia la salida. |
| N5 | 2 | Descenso helado hacia carril bajo y trampolines altos. Remanso al pie. |
| N6 | 3 | Observatorio central con galerías de espejo, parry y triangulación. |
| N7 | 3 | Pozo vertical con balcones de pogo, riel y retorno. Bonus lateral de 45 s. |
| N8 | 3 | Patio de práctica, doble umbral, péndulo y corriente descendente conectados por altares. |
| N9 | 4 | Cuatro cámaras radiales, una por ranura, y corredor abrasivo al santuario. |
| N10 | 2 | Dos accesos laterales alimentan la puerta de la arena. Escudo antes de entrar. Cuatro pilares receptivos y victoria tras las tres fases de B2. |
