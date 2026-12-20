# Pedidos: qué hace la aplicación

Documentación funcional de la aplicación de pedidos. Dice qué tiene que hacer y con qué reglas, sin entrar en cómo se programa: eso lo decide el análisis técnico, `docs/analisis-diseno.md`, que se escribe a partir de este documento.

## Para qué sirve

Una tienda en línea de material informático vende a particulares y a empresas de toda España. El equipo de atención al cliente necesita una aplicación para seguir cada pedido desde que entra hasta que se entrega o se devuelve, y para que el total y las facturas salgan solos, con las condiciones de venta de la tienda.

La usa una sola persona cada vez, desde el navegador, y no hace falta iniciar sesión en la versión 1.

## Qué se guarda

| Dato | Qué tiene |
|---|---|
| Cliente | Nombre, correo, si es particular o empresa, y su zona: Península, Baleares o Canarias |
| Producto | Nombre, precio y si está a la venta |
| Código de descuento | El código, por ejemplo `VERANO10`, y el porcentaje que descuenta |
| Pedido | El cliente, las líneas, el código de descuento si lo hay, el estado, el total y la fecha de cada cambio de estado |
| Línea de pedido | El producto, la cantidad y el precio que tenía el producto al hacer el pedido |
| Factura | El pedido, la serie (F para las facturas, R para las rectificativas), el número, la fecha y el importe |

## Funcionalidades

| N.º | Funcionalidad | Qué hace |
|---|---|---|
| F-01 | Lista de pedidos | Enseña los pedidos, del más reciente al más antiguo, y deja filtrarlos por estado |
| F-02 | Ficha del pedido | Enseña el cliente, las líneas, el total, las fechas y las facturas de un pedido |
| F-03 | Crear un pedido | Para un cliente, con una o varias líneas y, si lo trae, un código de descuento |
| F-04 | Confirmar | Calcula el total con las condiciones de venta y emite la factura |
| F-05 | Enviar | Marca que el pedido ha salido del almacén |
| F-06 | Entregar | Marca que el cliente lo ha recibido |
| F-07 | Devolver | Recoge el motivo y emite la factura rectificativa |
| F-08 | Facturas del pedido | Enseña las facturas y rectificativas de un pedido |
| F-09 | Cancelar | Anula un pedido que todavía no ha salido, con su motivo |

## Cómo avanza un pedido

```mermaid
stateDiagram-v2
    [*] --> Pendiente: F-03 crear
    Pendiente --> Confirmado: F-04 confirmar
    Confirmado --> Enviado: F-05 enviar
    Enviado --> Entregado: F-06 entregar
    Entregado --> Devuelto: F-07 devolver
    Pendiente --> Cancelado: F-09 cancelar
    Confirmado --> Cancelado: F-09 cancelar
```

## Reglas de negocio

### Pedidos

| N.º | Regla |
|---|---|
| RN-01 | Un pedido es de un cliente que existe. |
| RN-02 | Cada línea es de un producto que existe y está a la venta. La cantidad va de 1 a 1000 unidades. |
| RN-03 | El precio de cada línea es el del producto en el momento de crear el pedido. Si el producto cambia de precio después, el pedido no cambia. |
| RN-04 | Un pedido nuevo empieza pendiente. Cada operación solo se puede hacer desde el estado anterior del diagrama: se confirma lo pendiente, se envía lo confirmado, se entrega lo enviado y se devuelve lo entregado. |
| RN-05 | Al confirmar se calcula el total con las condiciones de venta y se emite la factura por ese importe. |
| RN-06 | Un pedido se puede devolver durante los 30 días siguientes a la entrega. La devolución lleva un motivo, de 500 caracteres como mucho, y emite una factura rectificativa por el total en negativo. |
| RN-07 | Se puede cancelar un pedido pendiente o confirmado, nunca uno que ya ha salido. La cancelación lleva un motivo, de 500 caracteres como mucho. Si el pedido estaba confirmado, ya tenía factura, así que se emite su rectificativa. |
| RN-08 | Cada fecha de cambio de estado se guarda. |

### Facturas

| N.º | Regla |
|---|---|
| RN-09 | Las facturas se numeran por serie, seguidas y sin huecos: F-0001, F-0002… y R-0001, R-0002… |
| RN-10 | La factura se emite a la vez que cambia el pedido. Si el cambio no se guarda, la factura tampoco. |

### Condiciones de venta

El total de un pedido se calcula en este orden:

| N.º | Regla |
|---|---|
| RN-11 | **Por volumen**, en cada línea: a partir de 10 unidades, un 5 % menos. A partir de 50, además un 10 % menos sobre lo que ya queda. |
| RN-12 | **Empresas**: si el pedido de una empresa pasa de 1.000 €, un 3 % menos sobre el total. |
| RN-13 | **Código de descuento**: el porcentaje del código, sobre el total. Da igual cómo lo escriba el cliente: `verano10` y `VERANO10` son el mismo código. |
| RN-14 | **Gastos de envío**: a la Península y a Baleares, gratis a partir de 50 €; por debajo, 4,95 € y 9,95 €. A Canarias, 14,95 € por debajo de 50 € y 6,95 € a partir de ahí. Los 50 € se cuentan después de los descuentos. |
| RN-15 | **Impuesto**: el 21 % de IVA, o el 7 % de IGIC si el cliente está en Canarias. Se aplica sobre todo lo anterior, gastos de envío incluidos. |
| RN-16 | El total se redondea a dos decimales. |

El cálculo viene del sistema anterior, en `material/tarifas/`. Hace lo que dicen estas reglas, salvo lo que se ha apuntado como incidencia.

## Pantallas

| Pantalla | Qué se ve | Qué se puede hacer |
|---|---|---|
| Lista de pedidos | Número, cliente, fecha, estado y total de cada pedido | Filtrar por estado y abrir un pedido |
| Ficha del pedido | Lo de F-02 | Solo los botones de las operaciones que admite su estado. Devolver y cancelar piden el motivo |

Cuando una operación no se puede hacer, la pantalla lo explica con una frase, la de la regla que lo impide.

## Lo que no entra en la versión 1

Iniciar sesión, el pago, el control de existencias, el envío de correos y la gestión de clientes, productos y códigos de descuento, que se cargan con los datos de ejemplo.
