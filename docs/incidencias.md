# Incidencias abiertas

Las ha registrado el equipo de atención al cliente. Cada una dice lo que se ve y cómo reproducirla; la causa está por averiguar.

## INC-1 · No se puede confirmar un pedido con código de descuento

**Qué pasa.** El pedido 4 lleva el código de descuento `verano10`. Al pulsar *Confirmar*, la pantalla muestra un error y el pedido sigue pendiente. Los pedidos sin código se confirman bien.

**Cómo reproducirla.**

1. Arranca la API y el frontend.
2. Abre el pedido 4 y pulsa *Confirmar*.
3. La API responde con un 500, y en el terminal del backend aparece la traza de la excepción.

También se reproduce con la petición «Confirmar el pedido 4» de `Pedidos.http`.

**Resuelta.** La confirmación buscaba el código tal como lo escribió el cliente, y los códigos se guardan en mayúsculas: `verano10` no encontraba nada y la búsqueda lanzaba una excepción. RN-13 dice que da igual cómo se escriba. La prueba `ConfirmarAsync_CodigoEnMinusculas_AplicaSuDescuento` lo fija.

## INC-2 · Un pedido de 50 € justos paga gastos de envío

**Qué pasa.** Las condiciones de venta dicen que el envío es gratis a partir de 50 €. El pedido 8 suma 50 € en productos y, al confirmarlo, el total incluye gastos de envío.

**Cómo reproducirla.**

1. Abre el pedido 8 (dos alfombrillas de 25 €) y pulsa *Confirmar*.
2. El total sale 66,49 €. Sin envío serían 60,50 €: 50 € más el 21 % de impuesto.

**Resuelta.** El cálculo cobraba el envío con 50 € o menos, y RN-14 dice «a partir de 50 €». La prueba `CalcularTotal_CincuentaEurosJustos_NoCobraEnvio` lo fija.

## INC-3 · Los mensajes de error se ven en JSON

**Qué pasa.** Cuando una operación no se puede hacer, la pantalla enseña un bloque de JSON en vez de una frase que se entienda.

**Cómo reproducirla.**

1. Abre el pedido 6, que se entregó hace 45 días.
2. Escribe un motivo y pulsa *Devolver*.
3. La API responde con un 409, y debajo de los botones aparece el JSON de la respuesta entero. El motivo que interesa al usuario está dentro, en el campo `detail`: «El plazo de devolución es de 30 días desde la entrega.»

**Resuelta.** `fetchApi` lanzaba el cuerpo de la respuesta entero como mensaje. Ahora `mensajeDeError` saca el `detail` del `ProblemDetails`, o el primer error de validación en un 400. Las pruebas están en `frontend/src/services/api.test.ts`.
