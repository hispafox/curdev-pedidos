# Análisis y diseño: Pedidos

Cómo se construye lo que pide `docs/app/pedidos.md`. Es la fuente de verdad del código: las skills de cada capa leen de aquí los nombres, los campos y las rutas, y si algo no está aquí, se para y se pregunta.

## 1. Objetivo

Una API REST y una pantalla web para que atención al cliente siga cada pedido desde que entra hasta que se entrega, se devuelve o se cancela. El total y las facturas los calcula la API con las condiciones de venta de la tienda.

## 2. Stack

| Tecnología | Versión | Rol |
|---|---|---|
| ASP.NET Core, con controladores | .NET 10 | API REST |
| Entity Framework Core | 10 | Acceso a datos y migraciones |
| SQLite | | Base de datos en un fichero, `pedidos.db` |
| Scalar | | Documentación interactiva de la API, en desarrollo |
| Serilog | | Registro de peticiones en consola y en `logs/` |
| xUnit, EF Core InMemory y `WebApplicationFactory` | | Pruebas de la lógica y de la API |
| React con Vite y TypeScript | React 19 | La pantalla, en `frontend/` |

## 3. Arquitectura de capas

```
Controller → [DTO] → Service → [entidad] → LogicaNegocio → AppDbContext
```

| Carpeta | Qué hace | Qué no hace |
|---|---|---|
| `Models/` | Las entidades y sus enumeraciones | Validar ni decidir |
| `Data/` | `AppDbContext`, la configuración de cada tabla y los datos de ejemplo | Reglas de negocio |
| `Dtos/` | Los contratos de entrada y salida, con la validación de formato en DataAnnotations | Exponer entidades |
| `LogicaNegocio/` | Las reglas: estados, plazos, facturación. Lanza `ReglaNegocioException` | Conocer HTTP |
| `Tarifas/` | El cálculo del total, heredado del sistema anterior | |
| `Services/` | Convierte entre DTO y entidad y delega en la lógica | Decidir |
| `Controllers/` | Recibe el DTO, llama al servicio y traduce a HTTP | Lógica |
| `Tests/` | Las pruebas, en `LogicaNegocio/` e `Integracion/` | |
| `frontend/` | La pantalla | |

Nombres: `I<Recurso>Logica` y `<Recurso>Logica`, `I<Recurso>Service` y `<Recurso>Service`, `<Recurso>sController`. DTO de entrada `Crear<Recurso>Dto` y por operación `<Operacion><Recurso>Dto`; de salida, `<Recurso>Dto`.

## 4. Modelo de datos

Los nombres de `Pedido`, `LineaPedido`, `Cliente`, `TipoCliente` y `Zona` son los que usa el cálculo de tarifas heredado, y no se cambian.

### Cliente

| Campo | Tipo | Notas |
|---|---|---|
| `Id` | `int` | |
| `Nombre` | `string` | Obligatorio, 150 como mucho |
| `Email` | `string` | Obligatorio, 200 como mucho |
| `Tipo` | `TipoCliente` | `Particular` o `Empresa`. Se guarda como texto |
| `Zona` | `Zona` | `Peninsula`, `Baleares` o `Canarias`. Se guarda como texto |

### Producto

| Campo | Tipo | Notas |
|---|---|---|
| `Id` | `int` | |
| `Nombre` | `string` | Obligatorio, 150 como mucho |
| `Precio` | `decimal` | |
| `Activo` | `bool` | Si está a la venta. Por defecto, `true` |

### Descuento

| Campo | Tipo | Notas |
|---|---|---|
| `Id` | `int` | |
| `Codigo` | `string` | Se guarda en mayúsculas |
| `Porcentaje` | `decimal` | |
| `Activo` | `bool` | |

### Pedido

| Campo | Tipo | Notas |
|---|---|---|
| `Id` | `int` | |
| `ClienteId` y `Cliente` | `int`, `Cliente` | RN-01 |
| `FechaCreacion` | `DateTime` | UTC |
| `Estado` | `EstadoPedido` | `Pendiente`, `Confirmado`, `Enviado`, `Entregado`, `Devuelto` y `Cancelado`. Se guarda como texto |
| `CodigoDescuento` | `string?` | 30 como mucho |
| `Total` | `decimal?` | Vacío hasta que se confirma (RN-05) |
| `FechaConfirmacion`, `FechaEnvio`, `FechaEntrega`, `FechaDevolucion`, `FechaCancelacion` | `DateTime?` | UTC (RN-08) |
| `MotivoDevolucion`, `MotivoCancelacion` | `string?` | 500 como mucho |
| `Lineas` | `List<LineaPedido>` | Se borran con el pedido |

### LineaPedido

| Campo | Tipo | Notas |
|---|---|---|
| `Id` | `int` | |
| `PedidoId` | `int` | |
| `ProductoId` y `Producto` | `int`, `Producto` | RN-02 |
| `Cantidad` | `int` | De 1 a 1000 |
| `PrecioUnitario` | `decimal` | El del producto al crear el pedido (RN-03) |

### Factura

| Campo | Tipo | Notas |
|---|---|---|
| `Id` | `int` | |
| `PedidoId` | `int` | |
| `Serie` | `string` | `F` o `R` |
| `Numero` | `string` | `F-0001`, `R-0001`… (RN-09) |
| `FechaEmision` | `DateTime` | UTC |
| `Importe` | `decimal` | Negativo en las rectificativas |

## 5. Endpoints

Todos bajo `api/pedidos`. Una regla incumplida responde 409 con el motivo en `detail`; una entrada mal formada, 400; un pedido que no existe, 404.

| Verbo | Ruta | Cuerpo | Funcionalidad | Respuesta correcta |
|---|---|---|---|---|
| GET | `/api/pedidos?estado=` | | F-01 | 200 con la lista, de más reciente a más antiguo |
| GET | `/api/pedidos/{id}` | | F-02 | 200 con el pedido |
| POST | `/api/pedidos` | `CrearPedidoDto` | F-03 | 201 con el pedido y su dirección |
| POST | `/api/pedidos/{id}/confirmar` | | F-04 | 200 con el pedido |
| POST | `/api/pedidos/{id}/enviar` | | F-05 | 200 |
| POST | `/api/pedidos/{id}/entregar` | | F-06 | 200 |
| POST | `/api/pedidos/{id}/devolver` | `DevolverPedidoDto` | F-07 | 200 |
| GET | `/api/pedidos/{id}/facturas` | | F-08 | 200 con las facturas, por orden de emisión |
| POST | `/api/pedidos/{id}/cancelar` | `CancelarPedidoDto` | F-09 | 200 |

| DTO | Campos |
|---|---|
| `CrearPedidoDto` | `ClienteId`, `CodigoDescuento?` y `Lineas`, cada una con `ProductoId` y `Cantidad` |
| `DevolverPedidoDto` y `CancelarPedidoDto` | `Motivo`, obligatorio, 500 como mucho |
| `PedidoDto` | Los campos del pedido, el nombre del cliente y las líneas con el nombre de cada producto |
| `FacturaDto` | `Id`, `Serie`, `Numero`, `FechaEmision` e `Importe` |

## 6. Dónde se cumple cada regla

| Reglas | Dónde |
|---|---|
| RN-01, RN-02 y RN-03 | `PedidoLogica.CrearAsync`. El formato de la cantidad, en el DTO |
| RN-04 y RN-08 | Cada operación de `PedidoLogica` comprueba el estado de partida y guarda su fecha |
| RN-05 | `PedidoLogica.ConfirmarAsync` calcula el total y pide la factura |
| RN-13 | `PedidoLogica.ConfirmarAsync` busca el código de descuento sin distinguir mayúsculas |
| RN-11, RN-12, RN-14, RN-15 y RN-16 | `CalculadoraTarifas.CalcularTotal`, en `Tarifas/` |
| RN-06 | `PedidoLogica.DevolverAsync`, con el plazo en una constante |
| RN-07 | `PedidoLogica.CancelarAsync` |
| RN-09 y RN-10 | `FacturacionLogica` añade la factura al contexto y la guarda quien la pide, en el mismo `SaveChanges` |

## 7. Decisiones

- **SQLite.** Un fichero, sin servidor que instalar: cada persona arranca la aplicación en su ordenador.
- **Controladores en vez de minimal API.** Cada operación del pedido es una acción con su nombre, y la capa se reconoce a primera vista.
- **Sin repositorio genérico, mediador ni CQRS.** La lógica trabaja con el contexto de Entity Framework, y una capa más duplicaría código.
- **Las dependencias, por el constructor**, y la hora, con `TimeProvider`, para que las pruebas fijen el reloj.
- **Las reglas, en excepciones.** `ReglaNegocioException` lleva el motivo, y un manejador de la API la convierte en un 409 con ese motivo en `detail`, para que la pantalla lo enseñe tal cual.
- **El cálculo de tarifas se conserva** como llega del sistema anterior. Antes de cambiarlo se escriben las pruebas que fijan lo que hace hoy.
- **Datos de ejemplo al arrancar**, si la base de datos está vacía: un pedido en cada estado.

## 8. Plan de pruebas

| Qué | Dónde | Cómo |
|---|---|---|
| Las reglas de cada operación | `Tests/LogicaNegocio/` | Base de datos en memoria y `RelojFijo` para la hora. Un caso por regla y uno por cada estado de partida que no vale |
| La facturación | `Tests/LogicaNegocio/` | Numeración por serie y rectificativa en negativo |
| Cada endpoint | `Tests/Integracion/` | `WebApplicationFactory` con su propia base de datos. La respuesta correcta, la entrada no válida, el pedido que no existe y la regla incumplida |
| Scalar y `/health` | `Tests/Integracion/` | Que contestan en desarrollo |

## 9. Preguntas abiertas

- Si un código de descuento desactivado debe rechazarse al confirmar. Hoy el documento funcional no lo dice.
- La paginación de la lista, cuando haya muchos pedidos.
- Quién puede usar la aplicación, cuando haya que iniciar sesión.
