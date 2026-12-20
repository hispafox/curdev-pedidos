---
name: pruebas
description: Escribe las pruebas de un cambio en la API, de la lógica y de integración, con el estilo del proyecto. Úsala al añadir o cambiar una regla o un endpoint, al corregir un error (la prueba que lo reproduce va primero) y antes de refactorizar código sin pruebas.
---

# Pruebas

Cada comportamiento nuevo o corregido tiene su prueba, y `dotnet test` pasa entero antes de dar el cambio por terminado. Las pruebas que ya existen no se cambian para que pasen.

## Qué se lee

- `docs/analisis-diseno.md`, secciones 6 y 8: qué regla cumple cada método y qué se prueba en cada sitio.
- Las pruebas que ya hay en la misma carpeta: se copia su forma.

## Pruebas de la lógica: `Tests/LogicaNegocio/`

- Una clase por clase de lógica: `PedidoLogicaTests`.
- Base de datos en memoria con `BaseDatosPruebas.CrearContexto()` y la hora fija con `RelojFijo`, que se pasa en lugar del `TimeProvider`. Nunca la hora real.
- Nombre: `Metodo_Situacion_Resultado`, en castellano: `DevolverAsync_FueraDePlazo_LanzaReglaNegocio`.
- Un caso por regla RN-xx, uno por cada estado de partida que no vale y uno con el pedido que no existe (devuelve `null`).
- Una regla incumplida se comprueba con `Assert.ThrowsAsync<ReglaNegocioException>`.
- Si el número no es evidente, un comentario con la cuenta: `// 100 - 10 % = 90, más el 21 % = 108,90`.

```csharp
[Fact]
public async Task EnviarAsync_PedidoPendiente_LanzaReglaNegocio()
{
    await using var contexto = CrearContexto();
    var pedido = await CrearPedidoAsync(contexto, EstadoPedido.Pendiente);

    await Assert.ThrowsAsync<ReglaNegocioException>(() => CrearLogica(contexto).EnviarAsync(pedido.Id));
}
```

## Pruebas de integración: `Tests/Integracion/`

- Levantan la API en memoria con `FabricaApi`, que le da su propia base de datos con los datos de ejemplo. Van en la colección `ApiSinParalelo`.
- Una prueba por cada respuesta posible del endpoint: la correcta, la entrada mal formada (400), el pedido que no existe (404) y la regla incumplida (409, con el motivo en `detail`).
- Los pedidos de ejemplo que usa la clase se dicen en un comentario encima de ella.
- Cada prueba que cambia un pedido usa uno que ninguna otra prueba de la clase toca, porque comparten la base de datos.

## Código heredado sin pruebas

Antes de tocarlo, se escriben pruebas de caracterización: fijan lo que hace hoy, aunque esté mal. Si un resultado no coincide con el documento funcional, se apunta, pero la prueba fija lo que hace hoy. Se corrige después, con su propia prueba que falla primero.

## Al acabar

`dotnet test` y el número de pruebas que pasan. Di qué pruebas son nuevas y qué regla cubre cada una.
