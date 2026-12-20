# Reglas de revisión del proyecto de pedidos

Revisa cada pull request con estas reglas, además de las tuyas.

## Capas

- Un controlador solo llama a su servicio. Si usa el `AppDbContext` o una clase de `LogicaNegocio/`, márcalo.
- Las reglas de negocio están en `LogicaNegocio/` y lanzan `ReglaNegocioException`, que la API convierte en un 409. Un `try/catch` que se trague esa excepción o un 409 devuelto a mano en un controlador es un error.
- Una entidad de `Models/` nunca sale por la API: sale su DTO.

## Fechas y dinero

- La hora se pide al `TimeProvider` inyectado. Un `DateTime.Now` o `DateTime.UtcNow` en el código de la aplicación es un error.
- Los importes van en `decimal`. Un `double` o un `float` con dinero es un error.

## Pruebas

- Un cambio en `LogicaNegocio/`, `Tarifas/` o `Controllers/` trae sus pruebas. Si no las trae, pídelas.
- Si se toca `Tarifas/CalculadoraTarifas.cs`, las pruebas de caracterización de `Tests/Tarifas/` siguen en el mismo pull request. Si alguna cambia de valor esperado, el pull request tiene que decir qué regla lo justifica.

## Base de datos

- Un cambio en `Models/` o en `Data/AppDbContext.cs` trae su migración.
- No se edita una migración que ya está en `main`.
