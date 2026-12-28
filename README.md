# Vulpes portal: Knot

Juego de plataformas y puzles cooperativos en 2D para navegador, desarrollado en Unity 6000.7.1f1 (WebGL). Incluye campaña en solitario o en dúo y exploración libre.

[Guía de instalación y desarrollo](./gu_a_de_onboarding_vulpes_portal_knot.md) · [Diseño del juego](./docs/game/master-spec.txt) · [Historial de main](https://github.com/RafaVIP/Vulpes-Portal-Knot/commits/main/) · [Historial de versiones](./historial_de_versiones.md)

## Publicación en GitHub Pages

El [sitio del juego](https://rafavip.github.io/Vulpes-Portal-Knot/) requiere que Settings → Pages publique desde la rama `gh-pages` y la carpeta `/(root)`. El sitio ofrece solitario, dúo local y dúo en línea por invitación directa. Cada despliegue identifica la build por el contenido de WebGL para impedir conexiones entre versiones distintas.

En cada copia autorizada, activa la publicación con `git config --local vulpes.publishPages true`. Ejecuta `./scripts/unity-cli.sh webgl` en Bash. Una compilación exitosa prepara el sitio y publica los cambios en `gh-pages` sin modificar el índice de trabajo. Una build idéntica no repite el commit. La publicación incluye los cambios locales compilados aunque no estén en `main`.

Para validar el paquete sin publicarlo usa `bash scripts/publish-webgl.sh --check`. Para reintentar una publicación usa `bash scripts/publish-webgl.sh`. Para desactivar el envío automático usa `git config --local vulpes.publishPages false`. Las compilaciones manuales desde el editor no ejecutan el script.

## Jugar en línea desde dos equipos

1. P1 abre [el juego](https://rafavip.github.io/Vulpes-Portal-Knot/) y entra en **Partida en línea**. Elige ambos personajes y pulsa **Crear invitación**. Para continuar el guardado local de dúo del anfitrión, usa **Invitar desde mi partida guardada**.
2. P1 pulsa **Copiar invitación**, envía el enlace completo por privado y deja abierta esa pestaña.
3. P2 abre el enlace, pulsa **Aceptar invitación**, selecciona **Copiar respuesta** y se la envía a P1. Si el chat no reconoce el enlace, puede pegarlo completo en **Unirme con un enlace**. Ambos enlaces deben conservar el fragmento que comienza por `#`.
4. P1 pega la respuesta en el campo de la pestaña original y pulsa **Conectar**. Cada persona utiliza sus propios controles de jugador 1. El invitado controla a P2. P1 simula la partida y guarda en su navegador con **Guardar y salir**.

La invitación caduca al cerrar la pestaña o tras diez minutos en espera. Devuelve y pega la respuesta de inmediato, porque el navegador puede agotar antes el tiempo de negociación. Si cambia la build, recarguen ambos y generen una invitación nueva. Compártanlos solo entre ustedes porque contienen datos de la red. El juego utiliza WebRTC y el STUN de Google para descubrir rutas. No hay servidor de salas para las invitaciones ni retransmisión TURN. Si una red bloquea la conexión directa, prueben otra red. Mantengan el juego en primer plano.

### Servidor local y pruebas

La opción **Servidor local** conserva el cliente HTTP de códigos de seis caracteres, ICE incremental y guardado remoto. El proyecto configura `http://localhost:8787` en `StreamingAssets/net-config.json`. En el repositorio, `signaling-server` contiene el almacén de salas en Go y sus pruebas. Faltan el ejecutable y las rutas HTTP descritas en su README. Desde Pages se necesita HTTPS para ese modo opcional. El modo de invitaciones funciona independientemente de esa API.

Ejecuta `node scripts/test-duo.cjs` para probar el intercambio con descripciones simuladas y `./scripts/unity-cli.sh editmode` para probar los controles y el estado del juego. Después del despliegue, abre dos clientes, intercambia los enlaces, mueve P2 y confirma que P1 ve su movimiento. Repite en sentido contrario.

## Historial de versiones

El historial completo se conserva en su propio archivo:

➡️ [Historial de versiones](./historial_de_versiones.md)

Cada entrada corresponde a un push a `main`. La numeración es interna y comienza con la primera compilación local verificada en Windows. Las reglas de numeración y registro están al final de ese archivo.

## Servidor de señalización (webserver)

La implementación del servidor de señalización en Go se documenta en el readme dedicado:

➡️ [Readme de implementación — Servidor de Señalización](./signaling-server/readme.md)

El código fuente del servidor se encuentra en [`signaling-server/`](./signaling-server/).
