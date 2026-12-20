# Laboratorios

Doce prácticas sobre el mismo proyecto, la aplicación de pedidos de una tienda de material informático. Empiezas con la documentación y acabas con la aplicación en GitHub, construida con el agente: primero las normas, después las skills, después un equipo de agentes y al final la revisión del pull request.

| N.º | Laboratorio | Sesión | Min | Qué necesitas | Qué te llevas |
|---|---|---|---|---|---|
| 1 | [El entorno, AGENTS.md y dos reglas](lab-01-entorno-y-reglas.md) | 1 | 50 | Grok Build y Git | Las normas del equipo, escritas para el agente |
| 2 | [El análisis y tu primera skill](lab-02-analisis-y-primera-skill.md) | 1 | 50 | Grok Build | El análisis técnico, escrito con tu skill |
| 3 | [Las skills de cada capa](lab-03-las-skills-de-cada-capa.md) | 2 | 40 | Grok Build y .NET 10 | La lista y la ficha de pedidos, hechas por capas |
| 4 | [Confirmar un pedido, revisado antes de guardarlo](lab-04-revisar-lo-que-hace.md) | 2 | 35 | Grok Build y .NET 10 | La confirmación, revisada y con su commit |
| 5 | [El equipo de agentes](lab-05-el-equipo-de-agentes.md) | 3 | 30 | Grok Build y .NET 10 | Seis agentes, probados por separado |
| 6 | [Cancelar un pedido, con el orquestador](lab-06-cancelar-con-el-orquestador.md) | 3 | 45 | Grok Build y .NET 10 | Una funcionalidad hecha por el equipo, con una sola orden |
| 7 | [La pantalla de pedidos](lab-07-las-pantallas.md) | 4 | 40 | Grok Build, .NET 10 y Node | La pantalla en React, y las incidencias |
| 8 | [El cálculo de tarifas, con red](lab-08-tarifas-con-red.md) | 4 | 55 | Grok Build y .NET 10 | El código heredado, con pruebas y reordenado |
| 9 | [Dos incidencias, depuradas hasta la prueba](lab-09-depurar-dos-incidencias.md) | 5 | 45 | Grok Build y .NET 10 | Dos arreglos, cada uno con su prueba |
| 10 | [Revisión, privacidad y riesgos](lab-10-revision-privacidad-y-riesgos.md) | 5 | 30 | Grok Build y .NET 10 | La lista de revisión, las reglas de Bugbot y lo que el agente no lee |
| 11 | [Proyecto final: de un issue a un pull request](lab-11-de-issue-a-pull-request.md) | 6 | 170 | Todo lo anterior, GitHub y su CLI | Un cambio de principio a fin, revisado en parejas |
| 12 | [La política del equipo](lab-12-la-politica-del-equipo.md) | 6 | 35 | Grok Build | La política, escrita entre todos |

Qué se hace en cada sesión, con sus horas: [PLAN-POR-DIAS.md](PLAN-POR-DIAS.md). Qué instalar y cómo descargar el proyecto: [INSTALACION.md](../INSTALACION.md).

## Cómo se encadenan

```mermaid
flowchart LR
    subgraph S[Las skills]
        L1[1 AGENTS.md<br/>y reglas] --> L2[2 Análisis<br/>y primera skill] --> L3[3 Skills<br/>de cada capa] --> L4[4 Confirmar,<br/>revisado]
    end
    subgraph A[Los agentes]
        L5[5 El equipo] --> L6[6 Cancelar con<br/>el orquestador]
    end
    subgraph G[El trabajo de cada día]
        L7[7 La pantalla] --> L8[8 Tarifas<br/>con red] --> L9[9 Dos<br/>incidencias] --> L10[10 Revisión<br/>y riesgos] --> L11[11 De issue a<br/>pull request] --> L12[12 La política]
    end
    L4 --> L5
    L6 --> L7
```

Cada hoja marca con 📘 el momento en que aparece un concepto nuevo. Los tiempos son para hacerlo con calma: en clase se hace lo principal, y el resto queda para después.

**Una norma para todos:** solo datos inventados. Nada de código, clientes ni nombres reales de tu empresa.

## Dos carpetas

Trabajas en `mi-pedidos`, tu carpeta, que se crea en el laboratorio 1. `curdev-pedidos` es la referencia: una rama por paso, con lo de ese paso hecho, para comparar.

| Rama de la referencia | Trae hecho |
|---|---|
| `paso-1-contexto` | El laboratorio 1 |
| `paso-2-analisis` | El laboratorio 2 |
| `paso-3-skills` | Los laboratorios 3 y 4 |
| `paso-4-equipo` | El laboratorio 5 |
| `paso-5-orquestador` | El laboratorio 6 |
| `paso-6-pantallas` | El laboratorio 7 |
| `paso-7-tarifas` | Los laboratorios 8 y 9 |
| `paso-8-final` | Los laboratorios 10, 11 y 12 |

## Si te quedas atrás

Trae a tu carpeta el paso que te falta, sin nada pendiente. Por ejemplo, para empezar el laboratorio 5 sin haber acabado el 4:

```powershell
git fetch https://github.com/hispafox/curdev-pedidos.git paso-3-skills
git checkout FETCH_HEAD -- .
git commit -m "Traigo el paso 3 de la referencia"
```

| Para empezar el laboratorio | Trae |
|---|---|
| 3 | `paso-2-analisis` |
| 5 | `paso-3-skills` |
| 6 | `paso-4-equipo` |
| 7 | `paso-5-orquestador` |
| 8 | `paso-6-pantallas`. Este se trae siempre: lo pide el propio laboratorio |
| 9 | `paso-7-tarifas` no sirve, porque ya trae los arreglos. Haz antes el laboratorio 8 |
| 10 y 11 | `paso-7-tarifas` |

## Si no puedes instalar algo

Sigue la demostración con la hoja delante y marca las comprobaciones sobre lo que se ve en pantalla. Las peticiones están escritas enteras para que repitas el laboratorio cuando lo tengas.
