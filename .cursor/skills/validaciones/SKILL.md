---
name: validaciones
description: 'Añade validaciones de entrada y reglas de negocio a la capa de lógica y a los DTOs. Úsalo cuando quieras asegurarte de que los datos recibidos son correctos antes de persistirlos, comprobar la existencia de recursos por identificador, o añadir restricciones de dominio.'
---

# Skill: Añadir Validaciones

## Cuándo usar este skill

- El usuario pide "añadir validaciones", "validar los datos de entrada", "comprobar que los datos son correctos"
- Se quiere asegurar que los campos obligatorios no lleguen vacíos
- Se quiere comprobar la existencia de un recurso por id antes de operar con él
- Se quieren añadir restricciones de dominio (p. ej. no confirmar un pedido que ya está confirmado)

## Prerequisitos

Antes de usar este skill, deben existir:
1. Los DTOs en `Dtos/`. Si no existen, ejecutar primero el skill `dto`.
2. Las clases de lógica de negocio en `LogicaNegocio/`. Si no existen, ejecutar primero el skill `logica-negocio`.

## Procedimiento

### Paso 1 — Leer el contexto

Leer los siguientes ficheros antes de generar nada:

- [`docs/analisis-diseno.md`](../../docs/analisis-diseno.md) — sección 4 (restricciones de campos) y sección 5 (reglas de negocio por endpoint)
- [`AGENTS.md`](../AGENTS.md) — convenciones de código del proyecto
- Los DTOs en `Dtos/` — para saber qué campos validar
- Las implementaciones en `LogicaNegocio/` — para saber dónde añadir la lógica de validación

### Paso 2 — Añadir anotaciones de validación a los DTOs de entrada

Abrir los DTOs `Crear<Recurso>Dto` y `Actualizar<Recurso>Dto` y añadir anotaciones de validación de `System.ComponentModel.DataAnnotations` según las restricciones del análisis:

```csharp
public class DevolverPedidoDto
{
    [Required(ErrorMessage = "El motivo es obligatorio")]
    [MaxLength(500, ErrorMessage = "El motivo no puede superar 500 caracteres")]
    public string Motivo { get; set; } = string.Empty;
}
```

#### Anotaciones habituales

| Restricción | Anotación |
|---|---|
| Campo obligatorio | `[Required]` |
| Longitud máxima | `[MaxLength(n)]` |
| Longitud mínima | `[MinLength(n)]` |
| Rango numérico | `[Range(min, max)]` |
| Formato de email | `[EmailAddress]` |
| Solo si se envía, debe cumplir regla | Usar tipo nullable + `[MaxLength]` |

**Nota**: con `[ApiController]`, ASP.NET Core valida el `ModelState` automáticamente antes de llamar al action method y devuelve `400 Bad Request` si hay errores — no hace falta código adicional en el controlador.

### Paso 3 — Añadir validación de existencia en la lógica de negocio

En los métodos de `LogicaNegocio/` que reciben un `id` (`ActualizarAsync`, `EliminarAsync`, y los métodos de acción), el patrón de "comprobar existencia" ya debería estar:

```csharp
var existente = await _contexto.<Recurso>s.FindAsync(id);
if (existente is null)
    return null; // El servicio convierte esto en 404
```

Verificar que **todos** los métodos que usen un `id` sigan este patrón. Si alguno no lo hace, corregirlo.

#### Validación de claves foráneas (FKs) en recursos relacionados

Cuando se añade un campo FK a una entidad existente (por ejemplo, `DireccionId` a `Pedido`), **verificar que la lógica de negocio de la entidad que contiene la FK valide su existencia antes de persistir**. Esto aplica tanto a `CrearAsync` como a `ActualizarAsync`.

**Pasos obligatorios:**
1. Identificar todas las entidades que referencian al nuevo recurso mediante FK (revisar `Models/` y `AppDbContext`).
2. Para cada entidad relacionada, abrir su `XxxLogica.cs` y localizar `CrearAsync` y `ActualizarAsync`.
3. Verificar si ya existe validación de FK para otras relaciones (por ejemplo, `UsuarioAsignadoId`). Si existe, añadir la nueva validación con el mismo patrón:

```csharp
// En XxxLogica.CrearAsync y ActualizarAsync
if (entidad.<NuevaFK>Id.HasValue &&
    !await _contexto.<NuevoRecurso>s.AnyAsync(r => r.Id == entidad.<NuevaFK>Id.Value))
    throw new ReglaNegocioException($"No existe {nombreRecurso} con Id {entidad.<NuevaFK>Id}.");
```

4. Si no existe ninguna validación de FK, crear la primera siguiendo el mismo patrón.

**Regla general:** Por cada FK nullable añadida a un modelo, la lógica que crea/actualiza esa entidad debe validar la existencia del recurso referenciado. Esto evita errores de violación de FK en SQLite que se manifiestan como `500 Internal Server Error` en lugar de un 409 con el motivo.

### Paso 4 — Añadir reglas de negocio específicas del análisis

La sección 6 del análisis dice qué método hace cumplir cada regla RN-xx. Cada regla incumplida se lanza como `ReglaNegocioException`, con un motivo que se pueda enseñar en pantalla tal cual. Ejemplos de este proyecto:

#### Validar que lo referenciado existe y se puede usar
```csharp
var producto = productos.SingleOrDefault(p => p.Id == linea.ProductoId);
if (producto is null || !producto.Activo)
    throw new ReglaNegocioException($"El producto {linea.ProductoId} no existe o no está a la venta");
```

#### Validar transición de estado
```csharp
public async Task<Pedido?> EnviarAsync(int id)
{
    var pedido = await _contexto.Pedidos.FindAsync(id);
    if (pedido is null) return null;
    if (pedido.Estado != EstadoPedido.Confirmado)
        throw new ReglaNegocioException("Solo se puede enviar un pedido confirmado");

    pedido.Estado = EstadoPedido.Enviado;
    pedido.FechaEnvio = _reloj.GetUtcNow().UtcDateTime;
    await _contexto.SaveChangesAsync();
    return pedido;
}
```

#### Validar un plazo
```csharp
var ahora = _reloj.GetUtcNow().UtcDateTime;
if (ahora > pedido.FechaEntrega!.Value.AddDays(PlazoDevolucionDias))
    throw new ReglaNegocioException($"El plazo de devolución es de {PlazoDevolucionDias} días desde la entrega");
```

La hora sale siempre del `TimeProvider` inyectado, para que las pruebas puedan fijarla.

### Paso 5 — El manejo de errores ya está hecho

No hay que tocar el servicio ni el controlador. `ManejadorReglasNegocio`, registrado en `Program.cs`, convierte cualquier `ReglaNegocioException` en un 409 con el motivo en `detail`, y la validación de los DTO la hace `[ApiController]`, que responde 400. El servicio no captura excepciones.

Si `ManejadorReglasNegocio` no existe todavía, créalo en `Controllers/` como un `IExceptionHandler` y regístralo con `AddExceptionHandler<ManejadorReglasNegocio>()` y `AddProblemDetails()`.

### Paso 6 — Confirmar

Informar al usuario con una lista de los ficheros modificados con sus rutas relativas y un resumen de las validaciones añadidas:
- DTOs actualizados con anotaciones
- Métodos de lógica con validación de existencia reforzada
- Reglas de negocio específicas añadidas

Como siguiente paso sugerir ejecutar el skill `servicio` si aún no se ha hecho, y después `pruebas`.
