# El equipo de agentes de Pedidos (en Grok Build)

Ampliar una API a mano tiene un ritmo conocido: piensas qué hay que hacer, lo escribes, compruebas que no has roto nada y lo guardas. Son cuatro sombreros distintos que se pone la misma persona. Aquí cada sombrero es un agente, y tú solo das la orden de salida con `/orquestador`. El plan, el código, la verificación y el commit vienen después sin que tengas que pedirlos uno a uno.

Este documento cuenta cómo está montado el equipo por dentro y por qué se decidió así. Las herramientas de cada agente son las skills de `.cursor/skills/`; el orden en que se aplican está en [skills-orquestacion.md](skills-orquestacion.md).

---

## 1. El mapa, de un vistazo

Tú hablas con uno solo, y ese uno reparte.

```mermaid
flowchart LR
    U([👤 Tú]) -->|"/orquestador funcionalidad"| O[🧭 Orquestador]
    U -.->|"/generador-pruebas"| T[🧪 Generador de pruebas]
    U -.->|"/auditor-calidad"| A[🔍 Auditor de calidad]
    O --> P[🔎 Planificador]
    O --> D[⚙️ Desarrollador]
    O --> V[✅ Verificador]
    O -->|git| GH[(Commit en<br/>feature/slug)]

    P -.escribe.-> PL[/docs/plan-*.md/]
    D -.edita.-> C[/código y pruebas/]
    V -.lee + dotnet build + dotnet test.-> C
    T -.escribe.-> TS[/Tests/]

    classDef orq fill:#1f6feb,color:#fff,stroke:#0b3d91;
    classDef sub fill:#238636,color:#fff,stroke:#0b3d91;
    classDef ext fill:#6e40c9,color:#fff,stroke:#0b3d91;
    class O orq;
    class P,D,V,T,A sub;
    class GH ext;
```

El orquestador es el único que toca Git. Los tres especialistas no saben que va a haber commit: lo suyo es leer, planear, escribir código y dar un veredicto. Esa separación es a propósito, y en la sección 4 se ve para qué sirve.

---

## 2. Quién hace qué

| Rol | Fichero | `readonly` | ¿Toca código? | Lo que deja |
|-----|---------|-----------|---------------|------------|
| **Orquestador** | `.cursor/agents/orquestador.md` | no | No | El commit y el resumen |
| **Planificador** | `.cursor/agents/planificador.md` | no | Solo el plan | `docs/plan-<slug>.md` |
| **Desarrollador** | `.cursor/agents/desarrollador.md` | no | Sí | Código y pruebas que compilan y pasan |
| **Verificador** | `.cursor/agents/verificador.md` | sí | No | Veredicto APROBADO o REVISAR |
| **Generador de pruebas** | `.cursor/agents/generador-pruebas.md` | no | Solo `Tests/` | Pruebas nuevas e informe |
| **Auditor de calidad** | `.cursor/agents/auditor-calidad.md` | sí | No | Informe con hallazgos y nota |

El planificador y el verificador no escriben código de producción. El planificador deja un `.md` y el verificador solo lee, compila y pasa las pruebas. Es la versión software de que quien pone el examen no lo corrige: el que verifica señala, y el que arregla es siempre el desarrollador.

---

## 3. El ciclo completo, paso a paso

Esto es lo que pasa desde que escribes `/orquestador` hasta que el cambio queda en su commit. El ejemplo es la cancelación de pedidos (F-09 del documento funcional).

```mermaid
sequenceDiagram
    autonumber
    actor U as 👤 Tú
    participant O as 🧭 Orquestador
    participant P as 🔎 Planificador
    participant D as ⚙️ Desarrollador
    participant V as ✅ Verificador
    participant G as Git

    U->>O: /orquestador cancelar un pedido pendiente (F-09)

    O->>P: requisito
    P-->>O: docs/plan-cancelar-pedido.md

    O->>D: ruta del plan
    D-->>O: código + pruebas, build y test en verde

    loop Hasta APROBADO (máx. 3)
        O->>V: ruta del plan
        alt REVISAR
            V-->>O: problemas concretos
            O->>D: informe del verificador
            D-->>O: correcciones
        else APROBADO
            V-->>O: ✅ APROBADO
        end
    end

    O->>G: rama feature/cancelar-pedido + commit
    O-->>U: Resumen: plan, ficheros, pruebas, vueltas
```

Lo mismo en una tabla, por si el diagrama no se ve:

| # | Paso | Quién | Qué hace |
|---|------|-------|----------|
| 1 | **Planificar** | Planificador | Escribe `docs/plan-<slug>.md` desde el documento funcional y el análisis |
| 2 | **Implementar** | Desarrollador | Aplica las skills del plan en orden, con sus pruebas; `dotnet build` y `dotnet test` |
| 3 | **Verificar** | Verificador | Compila, pasa las pruebas y repasa los criterios del plan: APROBADO o REVISAR |
| 4 | **Commit** | Orquestador | Rama `feature/<slug>` si estaba en `main`, mensaje con `commit-message` y commit |
| 5 | **Resumen** | Orquestador | Plan, ficheros tocados, pruebas y número de vueltas |

---

## 4. El bucle de verificación

Un control que solo aprueba o suspende sirve de poco. Este devuelve el trabajo con la lista de lo que falla, y el desarrollador vuelve a entrar. Hasta tres vueltas.

```mermaid
flowchart TD
    START([Plan implementado]) --> BUILD{build + pruebas<br/>+ criterios?}
    BUILD -->|✅ cumple| OK[APROBADO]
    BUILD -->|❌ falla| REV[REVISAR<br/>lista de problemas]
    REV --> CHECK{¿vuelta < 3?}
    CHECK -->|Sí| FIX[El desarrollador corrige] --> BUILD
    CHECK -->|No| STOP[⛔ Se para<br/>sin commit<br/>con lo pendiente]
    OK --> COMMIT[Commit]

    classDef good fill:#238636,color:#fff;
    classDef bad fill:#da3633,color:#fff;
    class OK,COMMIT good;
    class STOP,REV bad;
```

¿Por qué tres y no las que hagan falta? Porque un bucle sin tope es la receta para que un malentendido entre el plan y el código te queme la tarde. Si a la tercera el verificador sigue diciendo REVISAR, el orquestador para y no hace commit: deja los cambios sin guardar, te cuenta lo que quedó pendiente y decides tú.

---

## 5. La vida de una funcionalidad

```mermaid
stateDiagram-v2
    [*] --> Planificada: planificador
    Planificada --> Implementada: desarrollador
    Implementada --> EnRevision: verificador
    EnRevision --> Implementada: REVISAR (vuelta < 3)
    EnRevision --> Aprobada: APROBADO
    EnRevision --> Bloqueada: 3 vueltas sin aprobar
    Aprobada --> EnSuRama: commit en feature/slug
    EnSuRama --> [*]: pull request que revisa una persona
    Bloqueada --> [*]: informe de lo pendiente
```

Hay dos salidas válidas: la funcionalidad en su rama, lista para el pull request, o el informe de lo que no salió.

---

## 6. El auditor de calidad, fuera del ciclo

El orquestador no lo llama. Lo llamas tú cuando quieres una revisión a fondo de lo que hay: capas que se saltan, lógica en el controlador, `async` mal usado, consultas N+1, validaciones que faltan, convenciones de `AGENTS.md` que no se cumplen.

Trabaja en modo abogado del diablo: busca fallos y no los justifica. Compila, pasa las pruebas, recorre el código capa a capa y devuelve un informe con cada hallazgo (fichero, línea, riesgo y qué hacer), una nota de 0 a 100 y un veredicto: APROBADO, OBSERVACIONES o RECHAZADO. Si hay planes en `docs/plan-*.md`, además dice qué skill generó el código de cada hallazgo, y si el mismo fallo se repite en varios ficheros de una skill, propone corregir la skill.

Como es `readonly`, no escribe ficheros. Si quieres guardar el informe, pídele al agente principal que lo deje en `docs/auditoria-AAAA-MM-DD.md`.

```text
/auditor-calidad
/auditor-calidad Controllers/
/auditor-calidad LogicaNegocio/PedidoLogica.cs
```

---

## 7. El generador de pruebas, también fuera del ciclo

Cada funcionalidad ya trae sus pruebas, porque el desarrollador aplica la skill `pruebas`. El generador sirve para lo que se quedó sin cubrir y, sobre todo, para el código heredado: antes de tocar `Tarifas/CalculadoraTarifas.cs`, escribe pruebas de caracterización que fijan lo que el código hace hoy, aunque esté mal. Con esa red debajo ya se puede refactorizar.

```text
/generador-pruebas
/generador-pruebas PedidoLogica
/generador-pruebas Tarifas/CalculadoraTarifas.cs, pruebas de caracterización
```

Solo escribe en `Tests/`. Si una prueba descubre un error, no lo arregla: lo apunta en su informe.

---

## 8. Lo que pasa en Git

Cada funcionalidad va en su rama. Si el orquestador arranca en `main`, crea `feature/<slug>` antes del commit. No hace push: el pull request lo abre una persona, y otra lo revisa.

```mermaid
gitGraph
    commit id: "main"
    branch feature/cancelar-pedido
    commit id: "feat(PedidosController): cancelar pedido" tag: "orquestador"
    checkout main
    merge feature/cancelar-pedido id: "PR revisado"
```

---

## 9. Dónde está cada cosa

```text
curdev-pedidos/
├── AGENTS.md                      convenciones que leen todos los agentes
├── .cursor/
│   ├── rules/                     las dos reglas de siempre
│   ├── skills/                    las herramientas: una carpeta por skill
│   └── agents/                    el equipo: un .md por agente
├── docs/
│   ├── app/pedidos.md             el documento funcional (manda)
│   ├── analisis-diseno.md         el análisis técnico (fuente de verdad del código)
│   ├── skills-orquestacion.md     el orden de las skills
│   ├── ARQUITECTURA-AGENTES.md    este documento
│   └── plan-*.md                  los planes que deja el planificador
├── Models/ Dtos/ Data/ LogicaNegocio/ Services/ Controllers/
├── Tarifas/                       código heredado, sin tocar hasta tener pruebas
└── Tests/
```

---

## 10. Cómo es un agente en Grok Build

Un agente es un `.md` en `.cursor/agents/` con una cabecera y sus instrucciones:

```markdown
---
name: verificador
description: 'Verifica que el código cumple el plan... veredicto APROBADO o REVISAR.'
model: inherit
readonly: true
---

Eres el agente verificador de Pedidos...
```

Cuatro cosas que te ahorran sorpresas:

- **No hay lista de herramientas.** Un agente hereda todas las del que lo lanza. Lo único que lo limita es `readonly: true`, que le impide editar ficheros y lanzar órdenes que cambien algo.
- **`description` decide cuándo se usa.** El agente principal delega solo cuando la petición encaja con la descripción. Para no depender de eso, nómbralo con `/nombre`.
- **`model: inherit`** usa el mismo modelo que el chat.
- **La cadena tiene dos niveles.** El agente principal lanza al orquestador, y el orquestador a los tres especialistas. Un agente lanzado por otro agente ya no puede lanzar a nadie más, así que el equipo cabe justo y ninguno de los tres especialistas delega.

---

## 11. Cómo se usa

El ciclo entero es una línea:

```text
/orquestador cancelar un pedido pendiente con su motivo (F-09)
```

Y un agente suelto, sin el ciclo:

```text
/planificador planea la cancelación de pedidos (F-09)
/desarrollador implementa docs/plan-cancelar-pedido.md
/verificador verifica docs/plan-cancelar-pedido.md
```

---

## 12. Cuando algo no va

| Lo que ves | Lo que suele ser | Qué hacer |
|---|---|---|
| El agente no aparece al escribir `/` | El fichero no está en `.cursor/agents/` o `name` no coincide | `name` tiene que ser el nombre del fichero sin `.md`, en minúsculas |
| El verificador dice que no puede compilar | `readonly: true` no le deja lanzar `dotnet build` | Quítale `readonly` y vuelve a lanzarlo |
| El orquestador hace el trabajo él solo | No ha delegado en los especialistas | Pídeselo con sus nombres: «usa /planificador, /desarrollador y /verificador» |
| No hay commit | El verificador no llegó a APROBADO en tres vueltas | Lee lo pendiente, corrígelo o afina el plan, y vuelve a lanzar |
| Falla una prueba que antes pasaba | El cambio ha roto algo que ya funcionaba | Pásale el nombre de la prueba al desarrollador; la prueba no se toca |
