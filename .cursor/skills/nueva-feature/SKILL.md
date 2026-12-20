---
name: nueva-feature
description: 'Implementa una característica nueva de principio a fin: actualiza el análisis, crea o modifica el modelo, DTOs, base de datos, lógica de negocio, validaciones, servicio, controlador y pruebas en una sola pasada. Úsalo cuando quieras añadir una entidad nueva, un campo nuevo a una entidad existente, un endpoint nuevo, o cualquier feature que afecte a varias capas a la vez.'
---

# Skill: Implementar una Feature Completa

## Cuándo usar este skill

- El usuario quiere añadir una **entidad nueva** (p. ej. `Direccion`, `Transportista`)
- El usuario quiere añadir un **campo nuevo** a una entidad existente (p. ej. `ComentarioInterno` en `Pedido`)
- El usuario quiere añadir un **endpoint nuevo** que requiere cambios en varias capas
- El usuario pide "implementar X de principio a fin", "hacer todo el proceso para X", "añadir X a la aplicación"
- Cualquier cambio que toque más de dos capas simultáneamente

## Prerequisitos

- `docs/analisis-diseno.md` debe existir. Si no existe, ejecutar primero el skill `diseno-analisis`.
- `AGENTS.md` debe existir con las convenciones del proyecto.

---

## Procedimiento

### Paso 0 — Entender la petición

Leer los ficheros de contexto del proyecto antes de hacer nada:

- [`docs/analisis-diseno.md`](../../docs/analisis-diseno.md) — estado actual del modelo y endpoints
- [`AGENTS.md`](../AGENTS.md) — convenciones del proyecto

Identificar con precisión qué tipo de cambio implica la feature:

| Tipo de cambio | Capas afectadas |
|---|---|
| Nueva entidad con CRUD completo | Todas: análisis → modelo → DTO → BD → lógica → validaciones → servicio → controlador |
| Campo nuevo en entidad existente | Modelo → DTO → BD (migración) → lógica (si afecta reglas) → servicio (mapeo) |
| Endpoint nuevo en entidad existente | Análisis → lógica → servicio → controlador |
| Relación entre entidades (FK) | Modelo → DTO → BD → lógica → servicio |

Si la petición es ambigua, inferir el alcance más probable y continuar — no preguntar.

---

### Paso 1 — Actualizar `docs/analisis-diseno.md`

Es la **fuente de verdad** de todos los skills siguientes. Actualizar antes de tocar código.

#### 1a. Sección 4 — Modelo de datos

Si la feature introduce una entidad nueva, añadirla con todos sus campos, tipos y restricciones.  
Si añade campos a una entidad existente, actualizarlos en la tabla correspondiente.  
Si establece una relación (FK), documentarla explícitamente.

#### 1b. Sección 5 — Endpoints API REST

Si la feature expone endpoints nuevos, añadirlos a la tabla con verbo, ruta, descripción y respuesta esperada.  
Si modifica la respuesta de endpoints existentes (por campos nuevos en el DTO de salida), actualizar su descripción.

Guardar `docs/analisis-diseno.md` antes de continuar al Paso 2.

---

### Paso 2 — Modelo (`Models/`)

Ejecutar el skill [`modelo`](../modelo/SKILL.md):

- Si es entidad nueva: crear `Models/<NuevaEntidad>.cs` con las propiedades y relaciones de navegación.
- Si son campos nuevos: añadirlos a la clase existente respetando las reglas de nullability.
- Seguir todas las reglas del skill `modelo` (namespace, valores por defecto, sin anotaciones de datos, sin lógica).

---

### Paso 3 — DTOs (`Dtos/`)

Ejecutar el skill [`dto`](../dto/SKILL.md):

- Si es entidad nueva: crear `Dtos/<NuevaEntidad>Dtos.cs` con `Crear<Entidad>Dto`, `Actualizar<Entidad>Dto` y `<Entidad>Dto`.
- Si son campos nuevos: añadir los campos a los DTOs existentes de la entidad afectada.
- Nunca exponer propiedades de navegación ni claves foráneas internas en los DTOs de salida; exponer solo los datos que necesita el cliente.

---

### Paso 4 — Base de datos (`Data/`)

Ejecutar el skill [`base-de-datos`](../base-de-datos/SKILL.md):

- Añadir el `DbSet<NuevaEntidad>` a `AppDbContext` si es entidad nueva.
- Configurar la Fluent API: longitudes máximas, campos requeridos, índices únicos, relaciones.
- Generar la migración con un nombre descriptivo en PascalCase (p. ej. `AgregarDirecciones`, `AgregarComentarioInternoAPedido`).

```bash
dotnet ef migrations add <NombreMigración>
dotnet ef database update
```

> Verificar que la migración no borra datos existentes. Si altera una columna existente, asegurarse de que es compatible.

---

### Paso 5 — Lógica de negocio (`LogicaNegocio/`)

Ejecutar el skill [`logica-negocio`](../logica-negocio/SKILL.md):

- Si es entidad nueva: crear `I<Entidad>Logica.cs` y `<Entidad>Logica.cs` con los métodos CRUD básicos.
- Si son operaciones nuevas en entidad existente: añadir los métodos a la interfaz y la implementación existentes.
- Recordar: la lógica trabaja con entidades de dominio, nunca con DTOs.

---

### Paso 6 — Validaciones

Ejecutar el skill [`validaciones`](../validaciones/SKILL.md):

- En los DTOs de entrada (`Crear*Dto`, `Actualizar*Dto`): añadir `[Required]`, `[MaxLength]`, `[Range]` y demás anotaciones según las restricciones definidas en la sección 4 del análisis.
- En la lógica de negocio: añadir comprobaciones de existencia de recursos referenciados (p. ej. si `ClienteId` viene en el DTO, verificar que ese cliente existe antes de guardar) y las reglas RN-xx que el análisis asigna a la operación.

---

### Paso 7 — Servicio (`Services/`)

Ejecutar el skill [`servicio`](../servicio/SKILL.md):

- Si es entidad nueva: crear `I<Entidad>Service.cs` y `<Entidad>Service.cs`.
- Si son métodos nuevos: añadirlos a la interfaz y la implementación existentes.
- El servicio mapea DTO → entidad (entrada) y entidad → DTO (salida); delega toda operación a la lógica de negocio.
- Registrar **tanto la lógica como el servicio** en `Program.cs`:
  ```csharp
  builder.Services.AddScoped<I<Entidad>Logica, <Entidad>Logica>();
  builder.Services.AddScoped<I<Entidad>Service, <Entidad>Service>();
  ```

---

### Paso 8 — Controlador (`Controllers/`)

Ejecutar el skill [`controlador`](../controlador/SKILL.md):

- Si es entidad nueva: crear `Controllers/<Entidad>sController.cs` con los endpoints definidos en la sección 5.
- Si son endpoints nuevos en entidad existente: añadir los métodos de acción al controlador existente.
- El controlador no contiene lógica de negocio; solo recibe DTOs, llama al servicio y devuelve el resultado HTTP.

---

### Paso 9 — Pruebas (`Tests/`)

Ejecutar el skill [`pruebas`](../pruebas/SKILL.md):

- Una prueba por cada regla nueva o cambiada, en `Tests/LogicaNegocio/`.
- Una prueba de integración por cada respuesta posible de cada endpoint nuevo, en `Tests/Integracion/`.
- Si la feature corrige un error, la prueba que lo reproduce se escribe antes que el arreglo, y se ve fallar.

---

### Paso 10 — Frontend (`frontend/`)

Si `frontend/` existe, ejecutar el skill `frontend-react` para:

- Actualizar los tipos TypeScript con los campos nuevos del DTO de salida
- Actualizar el servicio de la API si hay endpoints nuevos
- Actualizar la página y los componentes, con un botón solo para lo que se puede hacer en cada estado

Si `frontend/` no existe, saltar este paso.

---

### Paso 11 — Compilar y probar

```bash
dotnet build
dotnet test
```

Resolver cualquier error antes de continuar. Si se ha tocado `frontend/`, también `npm run build` dentro de esa carpeta. Los errores más frecuentes al añadir una feature nueva son:

- Namespace incorrecto en el fichero nuevo.
- `DbSet` o registro en `Program.cs` olvidado (tanto `I<Entidad>Logica` como `I<Entidad>Service` deben tener su `AddScoped`).
- Mapeo incompleto en el servicio (campo nuevo no trasladado de DTO a entidad).
- Migración no generada después de cambiar `AppDbContext`.

---

### Paso 12 — Generar el mensaje de commit

Ejecutar el skill [`commit-message`](../commit-message/SKILL.md) con el resumen de todos los ficheros creados o modificados.

---

## Diagrama de ejecución

```mermaid
flowchart TD
    START([Petición de feature]) --> P0

    P0["Paso 0\nEntender la petición\nleer análisis + convenciones"]
    P1["Paso 1\nActualizar análisis\ndocs/analisis-diseno.md"]
    P2["Paso 2\nModelo\nModels/*.cs"]
    P3["Paso 3\nDTOs\nDtos/*.cs"]
    P4["Paso 4\nBase de datos\nData/AppDbContext.cs\n+ migración EF Core"]
    P5["Paso 5\nLógica de negocio\nLogicaNegocio/"]
    P6["Paso 6\nValidaciones\nDtos/ + LogicaNegocio/"]
    P7["Paso 7\nServicio\nServices/ + Program.cs"]
    P8["Paso 8\nControlador\nControllers/"]
    P9["Paso 9\nPruebas\nTests/"]
    P10["Paso 10\nFrontend\nsi existe"]
    P11["Paso 11\ndotnet build\n+ dotnet test"]
    P12["Paso 12\nCommit message"]

    P0 --> P1 --> P2 --> P3 --> P4 --> P5 --> P6 --> P7 --> P8 --> P9 --> P10 --> P11 --> P12

    style P0  fill:#f1f5f9,stroke:#64748b
    style P1  fill:#dbeafe,stroke:#3b82f6
    style P2  fill:#dcfce7,stroke:#16a34a
    style P3  fill:#fef9c3,stroke:#ca8a04
    style P4  fill:#e0f2fe,stroke:#0284c7
    style P5  fill:#fce7f3,stroke:#db2777
    style P6  fill:#fef3c7,stroke:#d97706
    style P7  fill:#ede9fe,stroke:#7c3aed
    style P8  fill:#ffedd5,stroke:#ea580c
    style P9  fill:#fef9c3,stroke:#ca8a04
    style P10 fill:#fce7f3,stroke:#db2777
    style P11 fill:#f0fdf4,stroke:#16a34a
    style P12 fill:#f1f5f9,stroke:#64748b
```

---

## Ejemplos de uso

### Ejemplo 1 — Nueva entidad con CRUD

> "Guardar varias direcciones de envío por cliente y elegir una al crear el pedido"

Alcance detectado: entidad nueva con relación FK a `Cliente`, y campo nuevo en `Pedido`.  
Pasos ejecutados: todos (0 → 12).  
Ficheros creados: `Models/Direccion.cs`, `Dtos/DireccionesDtos.cs`, migración, `LogicaNegocio/IDireccionLogica.cs` + impl., `Services/IDireccionService.cs` + impl., `Controllers/DireccionesController.cs`, sus pruebas.  
Ficheros modificados: `docs/analisis-diseno.md`, `Data/AppDbContext.cs`, `Models/Pedido.cs` (`DireccionId`), `Dtos/PedidosDtos.cs`, `LogicaNegocio/PedidoLogica.cs` (la dirección tiene que ser del cliente), `Program.cs`.

### Ejemplo 2 — Campo nuevo en entidad existente

> "Que atención al cliente pueda dejar un comentario interno en el pedido"

Alcance detectado: campo nuevo, sin reglas nuevas.  
Pasos ejecutados: 0, 1, 2 (campo en `Pedido`), 3 (campo en `CrearPedidoDto` y `PedidoDto`), 4 (migración), 5 (sin cambios en reglas), 6 (longitud máxima), 7 (mapeo del campo), 8 (sin cambios en controlador), 9, 10, 11, 12.  
Ficheros modificados: `docs/analisis-diseno.md`, `Models/Pedido.cs`, `Dtos/PedidosDtos.cs`, `Data/AppDbContext.cs`, `Services/PedidoService.cs`, `Tests/Integracion/PedidosApiTests.cs`.

### Ejemplo 3 — Endpoint nuevo sin entidad nueva

> "Poder cambiar el código de descuento de un pedido mientras está pendiente"

Alcance detectado: operación nueva en entidad existente, sin modelo nuevo.  
Pasos ejecutados: 0, 1 (nuevo endpoint en sección 5 y su regla en la 6), 3 (`CambiarDescuentoPedidoDto`), 5 (`CambiarDescuentoAsync` en `IPedidoLogica`), 6 (solo en pendiente, código existente), 7 (método en `IPedidoService`), 8 (`POST api/pedidos/{id}/descuento` en `PedidosController`), 9, 10, 11, 12.  
Pasos omitidos: 2 (sin cambio de modelo), 4 (sin cambio de DbContext).
