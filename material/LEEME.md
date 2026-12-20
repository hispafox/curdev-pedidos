# Material del sistema anterior

| Fichero | Qué es |
|---|---|
| `tarifas/CalculadoraTarifas.cs` | El cálculo del total de un pedido, tal como funcionaba en el sistema anterior. Aplica las condiciones de venta de `docs/app/pedidos.md` (RN-11 a RN-16) |

El cálculo se conserva tal cual porque es el que han usado hasta hoy las facturas. No tiene pruebas, y su código es de otra época: nombres de una letra, condiciones anidadas y los importes escritos dentro del método.

Usa las clases `Pedido`, `LineaPedido` y `Cliente`, con `TipoCliente` y `Zona`, del espacio de nombres `Pedidos.Models`. El análisis tiene que mantener esos nombres para que el fichero compile sin tocarlo.

Al crear el proyecto se mueve a `Tarifas/`. Se refactoriza en el laboratorio 8, con las pruebas escritas antes.
