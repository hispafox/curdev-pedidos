# curdev-pedidos: de la documentación a la aplicación

Repositorio de práctica para desarrollar con agentes en Grok Build, la aplicación que antes se llamaba Cursor. Es la aplicación de pedidos de una tienda en línea de material informático, en .NET y React, y se construye entera con el agente: primero las reglas del equipo, después las skills, después un equipo de agentes que planifica, programa y verifica, y al final la revisión del pull request.

**Para empezar:** [qué instalar y cómo descargarlo](INSTALACION.md) y [los laboratorios](labs/README.md).

## Qué hay aquí

| Carpeta | Contenido |
|---|---|
| `docs/app/` | Qué tiene que hacer la aplicación: funcionalidades, reglas de negocio y pantallas. Es de donde sale todo lo demás |
| `material/` | El cálculo de tarifas del sistema anterior, que la aplicación conserva |
| `labs/` | Doce laboratorios, del primer `AGENTS.md` al proyecto final |

## Una rama por paso

Cada rama trae hecho lo que se construye en ese paso. Si te quedas atrás, cambia de rama y sigue desde ahí.

| Rama | Qué añade |
|---|---|
| `main` | El punto de partida: la documentación funcional, el material y los laboratorios |
| `paso-1-contexto` | `AGENTS.md` y dos reglas de proyecto en `.cursor/rules/` |
| `paso-2-analisis` | El análisis técnico, `docs/analisis-diseno.md`, y la skill que lo escribe |
| `paso-3-skills` | Las skills de cada capa, la que las encadena y la del mensaje de commit, y la API de pedidos hecha con ellas |
| `paso-4-equipo` | El equipo de agentes: orquestador, planificador, desarrollador, verificador, auditor y generador de pruebas |
| `paso-5-orquestador` | Cancelar pedidos, hecho por el orquestador de principio a fin, con su plan |
| `paso-6-pantallas` | La lista y la ficha de pedidos en React, y las incidencias que ha apuntado atención al cliente |
| `paso-7-tarifas` | Las tarifas con pruebas de caracterización y refactorizadas, y dos incidencias resueltas |
| `paso-8-final` | La aplicación terminada: integración continua, plantilla de pull request, reglas de Bugbot y archivos que el agente no lee. Es la que hay que abrir para ver a dónde se llega |

## Cómo se arranca

Desde `paso-3-skills` hay API, y desde `paso-6-pantallas`, pantalla. Necesitas el SDK de .NET 10 y Node.js en una versión LTS. La primera vez, confía en el certificado de desarrollo con `dotnet dev-certs https --trust`.

Hacen falta dos terminales. En la primera, la API:

```powershell
dotnet run --launch-profile https
```

En la segunda, la pantalla. `npm install` solo hace falta la primera vez:

```powershell
cd frontend
npm install
npm run dev
```

Abre `http://localhost:5173`. Sale la lista de pedidos, cada uno en un estado distinto: entra en cualquiera y verás sus líneas, su total y sus facturas, con los botones de lo que se puede hacer con él.

La primera vez, la API crea la base de datos, `pedidos.db`, con cuatro clientes, seis productos, tres códigos de descuento y ocho pedidos. Para empezar de cero, detén la API y borra ese fichero.

## Para trabajar con la API

| Dirección o carpeta | Para qué |
|---|---|
| `https://localhost:5001/scalar` | Ver todas las peticiones de la API y probarlas desde el navegador. Solo en desarrollo |
| `https://localhost:5001/health` | Saber si la API llega a la base de datos: contesta «Healthy» |
| `Pedidos.http` | Las peticiones de ejemplo, para lanzarlas desde el editor |
| `logs/` | El registro de cada día: cada petición, con su respuesta y lo que ha tardado. Se guardan siete días. Qué se apunta se cambia en «Serilog», en `appsettings.json` |

## Cómo se lanzan las pruebas

No hace falta arrancar nada. Las de la API, en la carpeta del repositorio:

```powershell
dotnet test
```

Las de integración levantan la API en memoria con su propia base de datos. La pantalla se comprueba compilándola:

```powershell
cd frontend
npm run build
```

Los clientes, los productos y los pedidos son inventados.
