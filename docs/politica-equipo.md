# Política del equipo para trabajar con agentes

Lo que el equipo ha acordado para este proyecto. Cada punto dice dónde se configura o dónde está escrito.

## Permisos del agente

- **Modo de ejecución: Auto-review.** Se elige en Settings › Agents › Approvals & Execution. Combina una lista de órdenes permitidas, un entorno aislado y un clasificador en el servidor. Auto-review no es una barrera de seguridad: lo que de verdad protege es que todo pasa por una rama y un pull request.
- **Run Everything, nunca en este repositorio.**
- **Lo que no se lee:** `.cursorignore` deja fuera las bases de datos locales, los registros y los ficheros de secretos. El terminal y las herramientas MCP del agente pueden llegar a ellos igualmente, así que en el repositorio no hay ningún secreto, y los de desarrollo van en `appsettings.*.local.json`, que git ignora.

## Cómo entra un cambio

1. Todo cambio sale de un issue y va en su rama, `feature/<número>-<slug>`. La skill `github-flow` lo lleva del issue al pull request.
2. Una funcionalidad la hace el orquestador, con su plan en `docs/plan-<slug>.md`. Una corrección pequeña, la skill de la capa y `pruebas`.
3. El pull request sigue `.github/PULL_REQUEST_TEMPLATE.md` y cierra su issue.
4. La CI de `.github/workflows/ci.yml` compila y pasa las pruebas de la API y de la pantalla.
5. Bugbot revisa con las reglas de `.cursor/BUGBOT.md`. Se le puede volver a pedir con un comentario `cursor review` o `bugbot run`.
6. Una persona lee la diferencia entera y fusiona. Ni el agente ni Bugbot fusionan.

## Lo que se escribe para los agentes

| Fichero | Qué lleva | Quién lo cambia |
|---|---|---|
| `AGENTS.md` | El proyecto, cómo se trabaja y los límites | El equipo, en un pull request |
| `.cursor/rules/` | La arquitectura por capas y la definición de terminado | El equipo, en un pull request |
| `.cursor/skills/` | Cómo se hace cada capa, del análisis al commit | Quien cambie la convención |
| `.cursor/agents/` | El orquestador y su equipo | El equipo, en un pull request |
| `.cursor/BUGBOT.md` | Lo que Bugbot tiene que mirar | El equipo, en un pull request |

Una regla que el agente se salta dos veces se escribe en el fichero que toca, no se repite en el chat.

## Agentes en la nube

- Los Cloud Agents trabajan en máquinas virtuales en la nube, guardan una copia cifrada del código y salen a internet por defecto.
- En este proyecto se usan solo para issues que no necesitan datos de clientes ni acceso a la red interna, y entregan su trabajo como un pull request más, con la misma revisión.
