# Pedidos

Aplicación de gestión de pedidos de una tienda de material informático. Es el proyecto de trabajo del curso: sobre ella se escriben las reglas del agente, se arreglan incidencias y se añaden funcionalidades.

- **API**: ASP.NET Core con Entity Framework Core y SQLite.
- **Frontend**: React con Vite y TypeScript.
- **Pruebas**: xUnit, unitarias y de integración.

## Arrancar

Necesitas el SDK de .NET que fija `global.json`, Node.js en una versión LTS y el certificado de desarrollo de .NET (`dotnet dev-certs https --trust`, una vez por equipo).

```powershell
dotnet run --launch-profile https
```

La API queda en `https://localhost:5001`, con la documentación interactiva en `https://localhost:5001/scalar`. La primera vez crea `pedidos.db` y la llena con los datos de ejemplo.

En otro terminal:

```powershell
cd frontend
npm install
npm run dev
```

El frontend queda en `http://localhost:5173` y pasa las llamadas a `/api` a la API.

Para empezar con los datos de ejemplo limpios, para la API, borra `pedidos.db` y vuelve a arrancarla.

## Para trabajar con la API

| Dirección o carpeta | Para qué |
|---|---|
| `https://localhost:5001/scalar` | Ver todas las peticiones de la API y probarlas desde el navegador. Solo en desarrollo |
| `https://localhost:5001/health` | Saber si la API llega a la base de datos: contesta «Healthy» |
| `logs/` | El registro de cada día: cada petición, con su respuesta y lo que ha tardado. Se guardan siete días. Qué se apunta se cambia en «Serilog», en `appsettings.json` |

## Pruebas

```powershell
dotnet test
```

Las de integración levantan la API en memoria con su propia base de datos, así que no hace falta tenerla arrancada.

## Cómo está organizado

| Carpeta | Qué hay |
|---|---|
| `Models/` | Las entidades: cliente, producto, pedido con sus líneas, descuento y factura |
| `Data/` | El contexto de Entity Framework y los datos de ejemplo |
| `LogicaNegocio/` | Las reglas: qué estados admite cada operación, el plazo de devolución, la facturación |
| `Tarifas/` | El cálculo del total de un pedido, heredado del sistema anterior |
| `Services/` | La conversión entre entidades y DTO |
| `Controllers/` | Los endpoints de `api/pedidos`, sin lógica |
| `Tests/` | Las pruebas |
| `frontend/` | La pantalla de pedidos |
| `docs/` | Las incidencias abiertas |

Un pedido pasa por *Pendiente*, *Confirmado*, *Enviado* y *Entregado*, y se puede devolver hasta 30 días después de la entrega. Al confirmarlo se calcula el total y se emite la factura; al devolverlo, la factura rectificativa.

## Ramas

Cada bloque del curso tiene su rama, que parte del estado en que acaba el anterior. `main` es el punto de partida.
