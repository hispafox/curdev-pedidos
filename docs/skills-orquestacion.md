# Orquestación de skills: Pedidos

Qué skills tiene el proyecto, para qué sirve cada una, de qué depende y cómo se encadenan para construir la aplicación por capas. Las skills están en `.cursor/skills/`, cada una en su carpeta con su `SKILL.md`, y se llaman en el chat con `/` y su nombre: `/nueva-feature`.

Una skill no decide cuándo actuar: describe **cómo** se hace algo. Quien lee la petición, elige las skills y las aplica en orden es el agente.

---

## 1. Catálogo de skills

| Skill | Carpeta que genera | Responsabilidad |
|---|---|---|
| `diseno-analisis` | `docs/` | El análisis técnico, `docs/analisis-diseno.md`, escrito desde el documento funcional. Es la fuente de verdad de todo lo demás |
| `modelo` | `Models/` | Las entidades de dominio |
| `dto` | `Dtos/` | Los contratos de entrada y salida de la API |
| `base-de-datos` | `Data/` | `AppDbContext`, la configuración de cada tabla, las migraciones y los datos de ejemplo |
| `logica-negocio` | `LogicaNegocio/` | Las reglas de negocio y el acceso al contexto |
| `validaciones` | `Dtos/` + `LogicaNegocio/` | Las anotaciones de los DTO y las reglas RN-xx que lanzan `ReglaNegocioException` |
| `servicio` | `Services/` | El mapeo entre DTO y entidad, y la delegación en la lógica |
| `controlador` | `Controllers/` | La capa HTTP: recibe la petición, llama al servicio y devuelve la respuesta |
| `pruebas` | `Tests/` | Las pruebas de la lógica y de integración de cada cambio |
| `frontend-react` | `frontend/` | La pantalla: tipos espejo de los DTO, una función de servicio por endpoint y las acciones de la ficha del pedido |
| `nueva-feature` | _las que toque_ | **Detecta el alcance** de una petición en lenguaje natural y encadena las skills de las capas afectadas, del análisis al commit. No implementa nada por su cuenta: coordina a las demás |
| `commit-message` | — | El mensaje de commit, con las convenciones del proyecto |
| `github-flow` | — | Del issue al pull request con `gh`: leer el issue, crear su rama, abrir el pull request que lo cierra |

---

## 2. Flujo de ejecución: orden obligatorio

Las skills tienen dependencias estrictas. El diagrama muestra en qué orden se aplican y qué produce cada una:

```mermaid
flowchart TD
    A([Inicio]) --> DA

    DA["🔍 diseno-analisis\ndocs/analisis-diseno.md"]
    M["📦 modelo\nModels/*.cs"]
    DTO["📄 dto\nDtos/*Dtos.cs"]
    BD["🗄️ base-de-datos\nData/AppDbContext.cs\n+ migración"]
    LN["⚙️ logica-negocio\nLogicaNegocio/I*Logica.cs\nLogicaNegocio/*Logica.cs"]
    VA["✔️ validaciones\nDtos/ + LogicaNegocio/"]
    SV["🔀 servicio\nServices/I*Service.cs\nServices/*Service.cs"]
    CT["🌐 controlador\nControllers/*Controller.cs"]
    PR["🧪 pruebas\nTests/LogicaNegocio/\nTests/Integracion/"]
    CM["✅ commit-message\nMensaje de commit"]

    DA --> M --> DTO --> BD --> LN --> VA --> SV --> CT --> PR --> CM

    style DA fill:#dbeafe,stroke:#3b82f6
    style M  fill:#dcfce7,stroke:#16a34a
    style DTO fill:#fef9c3,stroke:#ca8a04
    style BD fill:#e0f2fe,stroke:#0284c7
    style LN fill:#fce7f3,stroke:#db2777
    style VA fill:#fef3c7,stroke:#d97706
    style SV fill:#ede9fe,stroke:#7c3aed
    style CT fill:#ffedd5,stroke:#ea580c
    style PR fill:#f0fdf4,stroke:#16a34a
    style CM fill:#f1f5f9,stroke:#64748b
```

---

## 3. Dependencias entre skills

Cada skill lee lo que han producido las anteriores como fuente de verdad. No infiere ni inventa: si falta lo que necesita, se para.

```mermaid
graph LR
    FU["docs/app/pedidos.md"]
    AD["docs/analisis-diseno.md"]
    MO["Models/"]
    DT["Dtos/"]
    DB["Data/AppDbContext.cs"]
    LN["LogicaNegocio/"]
    SV["Services/"]
    CT["Controllers/"]
    TE["Tests/"]
    PR["Program.cs"]

    FU -->|"F-xx y RN-xx"| AD
    AD -->|"sección 4"| MO
    AD -->|"secciones 4 y 5"| DT
    AD -->|"sección 4"| DB
    AD -->|"secciones 5 y 6"| LN
    AD -->|"sección 5"| SV
    AD -->|"sección 5"| CT
    AD -->|"sección 8"| TE

    MO -->|"tipos de entidad"| DB
    MO -->|"tipos de entidad"| LN
    DT -->|"firmas de métodos"| SV
    DT -->|"cuerpos de petición"| CT
    DB -->|"AppDbContext inyectado"| LN
    LN -->|"interfaz I*Logica"| SV
    SV -->|"interfaz I*Service"| CT
    LN -->|"reglas que probar"| TE
    CT -->|"respuestas que probar"| TE

    DB -->|"AddDbContext"| PR
    LN -->|"AddScoped I*Logica"| PR
    SV -->|"AddScoped I*Service"| PR
```

---

## 4. Arquitectura de capas generada

```mermaid
flowchart LR
    subgraph HTTP["Capa HTTP"]
        C["PedidosController\n[ApiController]"]
        MR["ManejadorReglasNegocio\nReglaNegocioException → 409"]
    end

    subgraph DTO_IN["DTOs de entrada (validados)"]
        DI["CrearPedidoDto\nDevolverPedidoDto\n[Required][MaxLength][Range]"]
    end

    subgraph DTO_OUT["DTOs de salida"]
        DO["PedidoDto\nFacturaDto"]
    end

    subgraph SVC["Servicio"]
        SS["PedidoService"]
    end

    subgraph BL["Lógica de negocio"]
        LS["PedidoLogica\n(estados, plazos, reglas)"]
        FL["FacturacionLogica"]
        TA["CalculadoraTarifas\n(heredada)"]
    end

    subgraph DATA["Acceso a datos"]
        DB["AppDbContext\n(EF Core + SQLite)"]
    end

    C -->|"recibe"| DI
    C -->|"llama"| SS
    SS -->|"devuelve"| DO
    SS -->|"delega"| LS
    LS --> FL
    LS --> TA
    LS -->|"accede"| DB
    FL -->|"accede"| DB
```

---

## 5. Flujo de una petición

Cómo viaja una devolución desde la pantalla hasta la base de datos y de vuelta, con sus validaciones:

```mermaid
sequenceDiagram
    actor Pantalla
    participant C as PedidosController
    participant S as PedidoService
    participant L as PedidoLogica
    participant DB as AppDbContext

    Pantalla->>C: POST /api/pedidos/5/devolver\n{ "motivo": "..." }
    Note over C: [ApiController] valida el DTO<br/>([Required], [MaxLength(500)])
    alt DTO no válido
        C-->>Pantalla: 400 Bad Request
    else DTO válido
        C->>S: DevolverAsync(5, DevolverPedidoDto)
        S->>L: DevolverAsync(5, motivo)
        alt El pedido no existe
            L-->>S: null
            S-->>C: null
            C-->>Pantalla: 404 Not Found
        else Regla incumplida (no entregado, fuera de plazo)
            L-->>C: ReglaNegocioException
            Note over C: ManejadorReglasNegocio
            C-->>Pantalla: 409 Conflict\n{ "detail": "El plazo de devolución..." }
        else Todo correcto
            L->>DB: estado Devuelto + factura rectificativa\nSaveChangesAsync()
            L-->>S: Pedido
            Note over S: Mapea entidad → PedidoDto
            S-->>C: PedidoDto
            C-->>Pantalla: 200 OK
        end
    end
```

---

## 6. `Program.cs`

Cada skill que genera clases registrables pone su registro en `Program.cs`:

| Registro | Lo pone |
|---|---|
| `AddDbContext<AppDbContext>` con SQLite y `Database.Migrate()` al arrancar | `base-de-datos` |
| `AddSingleton(TimeProvider.System)` | `logica-negocio`, la primera vez que una regla necesita la hora |
| `AddScoped<I*Logica, *Logica>()` | `logica-negocio` |
| `AddScoped<I*Service, *Service>()` | `servicio` |
| `AddExceptionHandler<ManejadorReglasNegocio>()` y `AddProblemDetails()` | `validaciones` |
| `AddControllers()` y `MapControllers()` | `controlador` lo comprueba |

---

## 7. Cuándo usar cada skill

Para una funcionalidad nueva, `nueva-feature` decide sola qué capas toca. Las skills sueltas sirven para rehacer o revisar una capa concreta:

| Situación | Skill |
|---|---|
| Ha cambiado `docs/app/pedidos.md` | `diseno-analisis` |
| Falta un campo o una entidad | `modelo`, y después `dto` y `base-de-datos` |
| Una regla no se cumple o falta | `validaciones` y `pruebas` |
| Un endpoint nuevo sobre algo que ya existe | `nueva-feature` |
| El código heredado se va a tocar | `pruebas`, primero las de caracterización |
| Algo nuevo de la API tiene que verse en la pantalla | `frontend-react` |
| Vas a hacer commit | `commit-message` |
| Te dan un número de issue, o hay que abrir el pull request | `github-flow` |

---

## 8. Convenciones de nombres por capa

| Capa | Interfaz | Implementación | Ejemplo |
|---|---|---|---|
| Lógica de negocio | `I<Recurso>Logica` | `<Recurso>Logica` | `IPedidoLogica` / `PedidoLogica` |
| Servicio | `I<Recurso>Service` | `<Recurso>Service` | `IPedidoService` / `PedidoService` |
| Controlador | — | `<Recurso>sController` | `PedidosController` |
| DTO de entrada para crear | — | `Crear<Recurso>Dto` | `CrearPedidoDto` |
| DTO de entrada de una operación | — | `<Operacion><Recurso>Dto` | `DevolverPedidoDto` |
| DTO de salida | — | `<Recurso>Dto` | `PedidoDto` |
| Entidad de dominio | — | `<Recurso>` | `Pedido` |
| Contexto de datos | — | `AppDbContext` | `AppDbContext` |
