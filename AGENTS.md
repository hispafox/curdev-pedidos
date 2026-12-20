# Pedidos

## Qué es

La API de pedidos de una tienda de material informático y la pantalla con la que atención al cliente los gestiona. La API es ASP.NET Core con Entity Framework Core y SQLite. El frontend, en `frontend/`, es React con Vite y TypeScript.

## Dónde está cada cosa

- `docs/app/pedidos.md`: qué tiene que hacer la aplicación, con sus funcionalidades (F-01…) y sus reglas de negocio (RN-01…). Manda sobre todo lo demás.
- `docs/analisis-diseno.md`: cómo se construye: modelo de datos, endpoints, capas y decisiones. Se escribe a partir del documento funcional y es la fuente de verdad del código.
- `material/`: lo que viene del sistema anterior. El cálculo de tarifas se mueve a `Tarifas/` al crear el proyecto.
- Si algo no está en esos documentos, pregunta. No lo rellenes con una suposición.

## Cómo se trabaja

- Compilar: `dotnet build`.
- Pruebas: `dotnet test`. Se lanzan antes de dar un cambio por terminado.
- Frontend: `npm run build` dentro de `frontend/` comprueba los tipos y compila, y `npm test` pasa sus pruebas.
- Las pruebas de la lógica van en `Tests/LogicaNegocio/` y las de integración contra la API, en `Tests/Integracion/`.
- Cambios en el modelo: `dotnet ef migrations add <Nombre>`. La API aplica las migraciones al arrancar.
- La API y el frontend los arranca una persona. `dotnet run` y `npm run dev` no terminan, así que un cambio se comprueba con las pruebas.
- Cada cambio va en su rama y termina en un pull request que revisa una persona. Nada se da por bueno sin haber leído la diferencia.

## Convenciones

- El código va en castellano: clases, métodos y variables. Los comentarios y los textos de la pantalla, en español.
- Las dependencias llegan por el constructor. Nunca se hace `new` de un servicio ni de una clase de lógica, porque las pruebas las sustituyen.
- Todo lo que accede a la base de datos es asíncrono, con `async` y `await`.
- Las interfaces llevan el prefijo `I`: `IPedidoLogica`.
- Una regla de negocio incumplida se lanza como `ReglaNegocioException`, y la API la convierte en un 409. Devolver `null` significa que el recurso no existe, y acaba en un 404.
- Las fechas se guardan en UTC y se convierten a la hora local solo en la pantalla. La hora se pide al `TimeProvider` inyectado, nunca a `DateTime.Now`, para que las pruebas puedan fijarla.
- Los importes son `decimal`.

## Límites

- `Migrations/` la genera Entity Framework y no se edita a mano.
- `Tarifas/CalculadoraTarifas.cs` viene del sistema anterior y no tiene pruebas. No se cambia sin escribir antes las pruebas que fijan lo que hace hoy.
- No se añaden paquetes de NuGet ni de npm sin decirlo en el resumen del cambio.
- Las pruebas que ya existen no se modifican para que pasen.
