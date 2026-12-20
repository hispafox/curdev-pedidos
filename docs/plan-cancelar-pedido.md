# Plan: Cancelar un pedido

> Generado por el agente planificador · 20-12-2026

## 1. Resumen

Atención al cliente puede anular un pedido que todavía no ha salido del almacén, dejando el motivo. Si el pedido ya estaba confirmado, tenía factura, así que se emite su rectificativa.

## 2. Requisitos funcionales

1. Cancelar un pedido pendiente, con un motivo obligatorio de 500 caracteres como mucho (F-09, RN-07).
2. Cancelar un pedido confirmado, con el mismo motivo, y emitir la factura rectificativa por el total con signo negativo (F-09, RN-07).
3. No dejar cancelar un pedido enviado, entregado, devuelto o ya cancelado (RN-07).
4. Guardar la fecha de cancelación en UTC (RN-08).

**Preguntas abiertas:** ninguna. El documento funcional y la sección 4 del análisis ya recogen el estado `Cancelado` y sus dos campos.

## 3. Cambios en el modelo de datos

### Entidades nuevas o modificadas

| Entidad | Campo | Tipo | Restricciones | Descripción |
|---------|-------|------|---------------|-------------|
| `Pedido` | `FechaCancelacion` | `DateTime?` | UTC | Cuándo se canceló |
| `Pedido` | `MotivoCancelacion` | `string?` | 500 como mucho | Por qué se canceló |
| `EstadoPedido` | `Cancelado` | valor nuevo | — | Último estado, sin salida |

### Migración necesaria

`AgregarCancelacion`: dos columnas nuevas en `Pedidos`, las dos nullable. El estado se guarda como texto, así que el valor nuevo del enum no cambia el esquema.

## 4. DTOs

### DTOs de entrada

```csharp
public class CancelarPedidoDto
{
    [Required(ErrorMessage = "El motivo de la cancelación es obligatorio")]
    [MaxLength(500, ErrorMessage = "El motivo no puede superar 500 caracteres")]
    public string Motivo { get; set; } = string.Empty;
}
```

### DTOs de salida

```csharp
// En PedidoDto, dos propiedades nuevas
public DateTime? FechaCancelacion { get; set; }
public string? MotivoCancelacion { get; set; }
```

## 5. Endpoints

| Verbo | Ruta | Cuerpo | Respuesta exitosa | Errores posibles |
|-------|------|--------|-------------------|-----------------|
| POST | `/api/pedidos/{id}/cancelar` | `CancelarPedidoDto` | 200 con el `PedidoDto` | 400 sin motivo o demasiado largo · 404 si no existe · 409 si ya ha salido o no admite cancelación |

## 6. Lógica de negocio

`PedidoLogica.CancelarAsync(int id, string motivo)`:

- Si el pedido no existe, devuelve `null`.
- Si el estado no es `Pendiente` ni `Confirmado`, lanza `ReglaNegocioException("Solo se pueden cancelar pedidos pendientes o confirmados.")`.
- Si estaba `Confirmado`, pide a `FacturacionLogica` la rectificativa.
- Pone `Estado = Cancelado`, `FechaCancelacion` con la hora del `TimeProvider` y `MotivoCancelacion`.

## 7. Capas afectadas

**Crear:**
- `Migrations/<fecha>_AgregarCancelacion.cs`
- `Tests/Integracion/CancelarPedidoApiTests.cs`

**Modificar:**
- `Models/Pedido.cs` — los dos campos y el valor `Cancelado`
- `Data/AppDbContext.cs` — longitud máxima de `MotivoCancelacion`
- `Dtos/PedidosDtos.cs` — `CancelarPedidoDto` y los dos campos de `PedidoDto`
- `LogicaNegocio/IPedidoLogica.cs` y `PedidoLogica.cs` — `CancelarAsync`
- `Services/IPedidoService.cs` y `PedidoService.cs` — `CancelarAsync` y el mapeo
- `Controllers/PedidosController.cs` — `POST {id}/cancelar`
- `Pedidos.http` — dos peticiones de ejemplo
- `Tests/LogicaNegocio/PedidoLogicaTests.cs` — las pruebas de la lógica

## 8. Pruebas a implementar

- `CancelarAsync_PedidoPendiente_LoCancelaSinFactura`: estado, fecha y motivo; ninguna factura (RN-07)
- `CancelarAsync_PedidoConfirmado_LoCancelaYEmiteLaRectificativa`: rectificativa de -121 € (RN-07)
- `CancelarAsync_PedidoEnviado_LanzaReglaNegocio`: lo que ya ha salido no se cancela (RN-07)
- `CancelarAsync_PedidoInexistente_DevuelveNull`
- `Cancelar_PedidoPendiente_Devuelve200`: integración, pedido 1 de los datos de ejemplo
- `Cancelar_PedidoConfirmado_EmiteLaRectificativa`: integración, pedido 2
- `Cancelar_SinMotivo_Devuelve400`
- `Cancelar_PedidoInexistente_Devuelve404`
- `Cancelar_PedidoEnviado_Devuelve409ConElMotivo`: integración, pedido 3

## 9. Criterios de aceptación

- `dotnet build` sin errores y `dotnet test` con todas las pruebas en verde, las 25 de antes y las 9 nuevas.
- La migración `AgregarCancelacion` añade solo las dos columnas.
- `POST /api/pedidos/{id}/cancelar` responde 200, 400, 404 y 409 en los casos de la sección 5.
- La rectificativa de un pedido confirmado sale en `GET /api/pedidos/{id}/facturas`.
- `Pedidos.http` tiene la cancelación de un pedido pendiente y la de uno enviado (409).

## 10. Skills a invocar

> Para ejecutar toda la cadena de una vez, usa el skill orquestador: `nueva-feature`.
> Para ejecutar skills individuales, llámalos en el orden indicado a continuación.

| Orden | Skill | Motivo (qué genera para esta feature) |
|-------|-------|---------------------------------------|
| 1 | `diseno-analisis` | **N/A**: el análisis ya recoge F-09, el estado `Cancelado` y el endpoint |
| 2 | `modelo` | Los dos campos de `Pedido` y el valor `Cancelado` |
| 3 | `dto` | `CancelarPedidoDto` y los dos campos de `PedidoDto` |
| 4 | `base-de-datos` | La longitud máxima y la migración `AgregarCancelacion` |
| 5 | `logica-negocio` | `CancelarAsync` en `IPedidoLogica` y `PedidoLogica` |
| 6 | `validaciones` | Las anotaciones del DTO y la regla RN-07 |
| 7 | `servicio` | `CancelarAsync` en el servicio y el mapeo de los campos nuevos |
| 8 | `controlador` | `POST api/pedidos/{id}/cancelar` |
| 9 | `pruebas` | Las 4 de lógica y las 5 de integración de la sección 8 |
| 10 | `commit-message` | El mensaje del commit |
