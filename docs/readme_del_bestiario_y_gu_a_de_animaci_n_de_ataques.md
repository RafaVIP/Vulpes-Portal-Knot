# Vulpes & Friends: Rift Knots — Guía del Bestiario (Unity 2D)

[Ver la lámina de referencia del bestiario](Gemini_Generated_Image_bad02c4357bfea35.jpeg)

Este documento define las **12 familias de enemigos (48 arquetipos)** con mecánicas de ataque simples, diferenciación entre **Solitario (sin hilo)** y **Dúo (con hilo morado)**, escalado progresivo de **Nivel 1 a Nivel 10**, y la **guía exacta de movimiento/animación** para implementar cada ataque en Unity 2D.

## Reglas de diseño y arquitectura en Unity 2D
- **Simplicidad por enemigo:** máximo **1 ataque principal**, sin *flowcharts* complejos ni estados encadenados dentro del mismo monstruo.
- **Estados del Animator:** cada enemigo se estructura en tres fases limpias: `Anticipate` (*telegraph* visual claro), `Attack` (*hitbox* activa y desplazamiento) y `Recover` (pausa de castigo).
- **Diferencia de modos:**
  - **Solitario:** plataformeo normal sin hilo morado; se apoya en salto, *pogo*, portales y cambio de héroe (`Tab`).
  - **Dúo:** incluye el **hilo morado**; los ataques de empuje, tirón o área pueden tensar o desgastar el vínculo.
- **Escalado N1 → N10:**
  - **Tier 1 (N1–2):** 1 eje, *telegraph* largo, poco castigo.
  - **Tier 2 (N3–5):** rebotes, ondas bajas y presión en rieles/plataformas.
  - **Tier 3 (N6–8):** proyectiles devolvibles por portal, tirones al hilo y sinergias con *Slam/Parry*.
  - **Tier 4 (N9–10):** mayor velocidad, zonas de negación de espacio y combinaciones de 2 tipos.

---

## Tier 1 — Base (Niveles 1–2)

### 1. Sanctuary (`Sanctuary.jpg`) — *Acólitos de Ceniza*
| Arquetipo | Ataque simple | Contra Solitario | Contra Dúo | Movimiento / Animación de ataque |
| :--- | :--- | :--- | :--- | :--- |
| **1. Novicio de Cal** | Carga recta corta | Saltar o golpear | Flanquear | Se agacha inclinando el torso atrás con polvo en los pies, se dispara recto con *squash* horizontal y frena derrapando con pausa larga. |
| **2. Incensario Lento** | 1 orbe en arco | Devolver con portal | Pasar por portal | Balancea el incensario en péndulo creciente hasta el ápice y lanza el orbe en parábola pesada. |
| **3. Estatua Vigía** | Golpe vertical al suelo | *Pogo* tras el golpe | *Slam* + remate | Alza la maza sobre la cabeza con leve temblor, cae en vertical con impacto seco y levanta un golpe de polvo corto. |
| **4. Portacirio** | Deja charco fijo | Saltarlo | Cruzar sin arrastrar | Detiene su marcha, inclina el cirio con giro de muñeca y deposita un charco que se expande en un segundo. |

### 2. Sky2 (`Sky2.jpg`) — *Céfiro Errante*
| Arquetipo | Ataque simple | Contra Solitario | Contra Dúo | Movimiento / Animación de ataque |
| :--- | :--- | :--- | :--- | :--- |
| **1. Vencejo de Vapor** | Picada diagonal | Paso lateral | Cortar con portal | Asciende un instante abriendo las alas, pliega el cuerpo en flecha y cruza en diagonal dejando estela de vapor. |
| **2. Cometa Cortante** | Barrido rasante | *Pogo* o salto | *Slide* / *Roll* | Retrocede en el aire, gira sobre su eje longitudinal y raspa el suelo recto con la cola cortante. |
| **3. Nube Cargada** | Rayo recto tras pausa | Castigar antes | Agruparse / separar | Se infla expandiendo su silueta (~1.5 s), vibra en su sitio y se contrae de golpe al disparar un haz recto. |
| **4. Veleta Hostil** | Empuje suave al girar | Mantener distancia | Anclar y cruzar | Acelera la rotación de sus aspas en el pivote y suelta un pulso radial corto sin desplazarse del eje. |

---

## Tier 2 — Cinética (Niveles 3–5)

### 3. Sky7 (`Sky7.jpg`) — *Picapedreros del Abismo*
| Arquetipo | Ataque simple | Contra Solitario | Contra Dúo | Movimiento / Animación de ataque |
| :--- | :--- | :--- | :--- | :--- |
| **1. Taladro de Riel** | Avanza en su riel | *Slam* para frenar | Fijar y cruzar | Gira la broca a alta velocidad con vibración del chasis y embiste pegado al riel hasta el tope o el *Slam*. |
| **2. Gólem de Cascajo** | Lanza 2 piedras | *Dash* entre huecos | Cubrir ángulos | Separa los brazos recogiendo escombros de su cuerpo, los arroja en dos ángulos abiertos y vuelve a su postura pesada. |
| **3. Vagoneta Poseída** | Embestida con rebote | Desviar con portal | Rebotar entre dúo | Toma impulso atrás en la vía, carga inclinada hacia delante y al chocar contra tope/portal rebota invirtiendo dirección. |
| **4. Martillero** | Onda baja al golpear | Salto limpio | *Pogo* en la onda | Levanta el martillo con giro de cintura, descarga un mazazo que aplasta su silueta y propaga una onda rasante. |

### 4. Sky4 (`Sky4.jpg`) — *Flora del Vacío*
| Arquetipo | Ataque simple | Contra Solitario | Contra Dúo | Movimiento / Animación de ataque |
| :--- | :--- | :--- | :--- | :--- |
| **1. Capullo Mordedor** | Mordisco frontal | *Poke* / portal | Cebo y golpe | Abre pétalos al máximo tensando el tallo, se lanza un tramo corto adelante y cierra mandíbulas de golpe. |
| **2. Espora-Mina** | Flota y explota | Empujar con onda | Mover con portal | Pulsa inflándose como globo con destellos violetas, frena su deriva y estalla expandiéndose en anillo de esporas. |
| **3. Látigo de Vid** | Barrido lateral | *Dash* hacia dentro | Re-anudar corto | Enrolla el tallo en espiral y lo desenrolla en arco horizontal para empujar hacia los bordes. |
| **4. Cáliz Escupidor** | 1 semilla con rebote | Devolver al cáliz | Rebote cruzado | Comprime el cáliz hacia abajo como fuelle y escupe una semilla con *stretch* que rebota una vez antes de asentarse. |

### 5. Ice (`Ice.jpg`) — *Escarcha Viva*
| Arquetipo | Ataque simple | Contra Solitario | Contra Dúo | Movimiento / Animación de ataque |
| :--- | :--- | :--- | :--- | :--- |
| **1. Carámbano Errante** | Patina sin frenar | *Pogo* o congelar | Bloquear carril | Baja el centro de gravedad y desliza el bloque sin desacelerar hasta chocar con muro o ancla. |
| **2. Gárgola Prismática** | Rayo fino recto | Reflejar con portal | Desvío en ángulo | Abre las alas exponiendo el cristal del pecho, alinea la cabeza y proyecta un haz recto con leve retroceso. |
| **3. Molde de Granizo** | Cae en 3 columnas | *Vuelo* corto | Relevo de cobertura | Se eleva fuera de cámara o se fragmenta en tres bloques alineados que caen en caída libre escalonada. |
| **4. Ventisca Cortante** | Viento lateral suave | *Belly Glide* | Acortar hilo | Gira de perfil, bate las alas en bucle rápido y proyecta ráfagas paralelas que empujan al jugador/hilo. |

---

## Tier 3 — Táctico / Rift (Niveles 6–8)

### 6. Sky3 (`Sky3.jpg`) — *Muralla de Nubes*
| Arquetipo | Ataque simple | Contra Solitario | Contra Dúo | Movimiento / Animación de ataque |
| :--- | :--- | :--- | :--- | :--- |
| **1. Ballestero de Bruma** | Virote recto rápido | *Parry* / portal | Rebotar al flanco | Tensa el arco con destello corto, suelta el virote con retroceso seco de hombros y recarga en su sitio. |
| **2. Tambor de Guerra** | Pulso acelera aliados | Eliminarlo primero | *Slam* + portal | Alza las mazas en ritmo visible y golpea el parche dos veces expandiendo anillos que aceleran aliados cercanos. |
| **3. Escudero del Cénit** | Embiste con escudo | Portal a la espalda | Pinza por detrás | Planta el escudo cerrando su silueta, avanza en trote pesado y golpea con el borde al detenerse. |
| **4. Vigía de Ráfaga** | Anillo que empuja | *Snap* de regreso | Re-anudar rápido | Gira el torso como turbina y expulsa un anillo de aire que se abre hacia fuera separando a los jugadores. |

### 7. Sky6 (`Sky6.jpg`) — *Puerto de Éter*
| Arquetipo | Ataque simple | Contra Solitario | Contra Dúo | Movimiento / Animación de ataque |
| :--- | :--- | :--- | :--- | :--- |
| **1. Bombardero de Ancla** | Deja caer 1 ancla | *Pogo* o esquiva | Cortar con portal | Sobrevuela el objetivo frenando un instante, suelta el ancla con tirón de cadena y sube recuperando altura. |
| **2. Cangrejo-Cañón** | Disparo doble rasante | Salto + corte aéreo | Fuego cruzado | Se ancla lateralmente en el riel, abre pinzas-cañón y dispara dos proyectiles paralelos con retroceso simétrico. |
| **3. Arponero del Rift** | Tirón recto corto | Romper línea con portal | *Snap* inverso | Apunta el arpón con línea guía breve, dispara en recto y recoge la cuerda tirando del cuerpo/objetivo. |
| **4. Corsario de Pólvora** | Rueda 1 barril | Redirigir con portal | Detonar en ruta | Patea el barril con giro de cadera dándole rotación continua y retrocede cubriéndose los oídos. |

### 8. Sky8 (`Sky8.jpg`) — *Tormenta de Campanario*
| Arquetipo | Ataque simple | Contra Solitario | Contra Dúo | Movimiento / Animación de ataque |
| :--- | :--- | :--- | :--- | :--- |
| **1. Campana Pararrayos** | Ondas en círculo | *Parry* / *Slam* | Sincronizar *Slam* | Inclina el bronce hacia un lado y repica con sacudida lateral enviando ondas concéntricas desde el borde. |
| **2. Eco de Bronce** | Golpea punto previo | Moverse en zig-zag | Rotar en espejo | Deja una silueta fantasma parpadeante en la posición anterior y replica el golpe con un *snap* retardado. |
| **3. Chispa Errante** | Arco entre metales | Evitar metal | Aislar con portal | Vibra en zigzag rápido y lanza un arco eléctrico quebrado hacia el anclaje metálico o portal más cercano. |
| **4. Badajo Colgante** | Péndulo constante | *Pogo* entre ciclos | Cruzar en ancla | Oscila en arco pendular continuo acelerando en el centro y frenando en los extremos sin cortar el ritmo. |

### 9. Eclipse (`Eclipse.jpg`) — *Sombra Solar*
| Arquetipo | Ataque simple | Contra Solitario | Contra Dúo | Movimiento / Animación de ataque |
| :--- | :--- | :--- | :--- | :--- |
| **1. Eclipsado** | Salto corto + tajo | Golpear tras el tajo | Cubrir espalda | Se disuelve en humo oscuro, reaparece a corta distancia y ejecuta un arco de tajo con desplazamiento frontal. |
| **2. Orbe Penumbral** | Orbe con curva suave | Absorber con portal | Desviar al núcleo | Orbita una vez alrededor del núcleo para tomar impulso y sale disparado curvando suavemente hacia el jugador. |
| **3. Vigía de Corona** | Cono oscuro fijo | Cambiar con `Tab` | Iluminar zona | Gira lentamente la corona hasta fijar el ángulo y proyecta un cono de sombra estable con bordes parpadeantes. |
| **4. Anillo Devorador** | Tirón débil al centro | *Snap* hacia fuera | Tirón compensado | Contrae su borde interior en pulsos rítmicos absorbiendo partículas y tirando suavemente hacia su centro. |

---

## Tier 4 — Maestría / Clímax (Niveles 9–10)

### 10. Quarantine (`Quarantine.png`) — *Contención Corrupta*
| Arquetipo | Ataque simple | Contra Solitario | Contra Dúo | Movimiento / Animación de ataque |
| :--- | :--- | :--- | :--- | :--- |
| **1. Portador de Espora** | Nube tóxica al morir | Remate a distancia | Aislar sin cortar | Al morir se infla un instante, colapsa hacia abajo y abre una nube de esporas que se expande y disipa. |
| **2. Cápsula Pulsante** | 4 tiros en cruz | Entrar entre tiros | Turnos de *parry* | Late hinchándose en cuatro ejes cardinales y dispara proyectiles simultáneos en cruz con leve retroceso. |
| **3. Centinela de Sello** | Muro temporal | Cruzar con portal | Abrir por triángulo | Despliega dos brazos-baliza hacia los lados proyectando una barrera vertical que vibra antes de apagarse. |
| **4. Destilador** | Charco resbaladizo | *Estela* / *Vuelo* | Re-anclar fuera | Agita el matraz con giro de muñeca y arroja un frasco que estalla esparciendo una lámina brillante en el suelo. |

### 11. Sky9 (`Sky9.jpg`) — *Astrónomos Caídos*
| Arquetipo | Ataque simple | Contra Solitario | Contra Dúo | Movimiento / Animación de ataque |
| :--- | :--- | :--- | :--- | :--- |
| **1. Prisma Centinela** | Haz con 1 rebote | Mover portal espejo | 2 rebotes al prisma | Gira su faceta hacia el objetivo, emite un haz recto y al tocar superficie/portal cambia dirección en un rebote. |
| **2. Astrolabio Armado** | Órbita fija de cortes | *Pogo* en hueco | Romper con *Slam* | Acelera el giro de sus anillos exteriores manteniendo los filos en trayectoria circular constante sin perseguir. |
| **3. Espectro de Tinta** | Repite último salto | Cambiar con `Tab` | Engañar con finta | Copia la pose de despegue con leve retardo visual y ejecuta el mismo arco de salto/caída en tinta oscura. |
| **4. Compás del Abismo** | Área marcada estalla | Salir del círculo | *Snap* conjunto | Abre las patas trazando un círculo en el suelo y, al cerrar el ángulo, colapsa hacia el centro con destello. |

### 12. Catedral (`Catedral.png`) — *Coro de la Ruina*
| Arquetipo | Ataque simple | Contra Solitario | Contra Dúo | Movimiento / Animación de ataque |
| :--- | :--- | :--- | :--- | :--- |
| **1. Acólito Encapuchado** | Triple tiro en fila | Devolver el último | *Parry* al último | Levanta las manos marcando tres tiempos cortos y lanza tres proyectiles en fila (el último con destello distinto). |
| **2. Serafín de Vitral** | Abanico aéreo corto | *Vuelo* / portal | Cubrir ángulo | Despliega las alas en abanico con tintineo de cristal y dispara fragmentos en ángulo cerrado descendiendo un poco. |
| **3. Gárgola de Incensario** | Barrido frontal | Castigar enfriamiento | Cortar con *Slam* | Toma aire echando el torso atrás y barre el frente con un arco bajo de fuego/seda antes de quedar jadeando. |
| **4. Campanero del Nudo** | Pulso de arena | *Pogo* + portal | Cierre con el nudo | Golpea el suelo con el báculo sincronizado al latido de la sala y libera un anillo expansivo rasante. |