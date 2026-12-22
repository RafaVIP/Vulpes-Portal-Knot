# Decisiones abiertas

Fuentes [GDD](../game/master-spec.txt) y [HTTP](../../signaling-server/readme.md). Cada responsable registra la resolución y la prueba correspondiente en handoffs/. Ninguna impide iniciar A2.

| ID | Evidencia y duda | Responsable y alcance bloqueado |
|---|---|---|
| B1 | HTTP §§3–4 limpia answer e ICE al reanudar, sin operación documentada para publicar una oferta nueva bajo el mismo código. | A5 valida con el responsable del servicio cómo renovar SDP. A6 exige reconexión tras cerrar ambas pestañas. Bloquea cierre remoto, no save ni primera conexión. |
| B2 | GDD §§2,4,7,8 limita el cambio a Panda en un pasaje y permite sustituir a cualquiera en otro. Fase 2 requiere tres kits para dos plazas. N5 menciona rebotes antes de N6. | A1 define parejas, sustituciones y rutas viables sin adelantar ranuras. Afecta N5 y jefe. |
| B3 | §§2–4 omiten salto, preset P2 concreto, radio, umbrales, daño, reparación y tiempos de habilidades. | A1 propone valores editables y A3 prueba dos jugadores. Pendiente ajuste definitivo. |
| B4 | §2 define respawn pero no qué ocurre al guardar en bonus, combate o sin arco. HTTP deja save opaco. | A1/A3 acuerdan punto de retorno y datos persistentes con A5 antes de cerrar restauración. |
| B5 | §1 describe cooperativo local. No especifica autoridad remota, cadencia, tolerancia a latencia ni desconexión. | A0/A2/A3/A5 validan propuesta v1 y criterios de pérdida de canal con A6 antes de congelar. |
| B6 | §§6–7 dan hitos, sin planos completos ni cantidades de nodos por mapa salvo N4. | A1 entrega fichas por nivel antes de cerrar cada mapa. |
