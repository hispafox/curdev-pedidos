# Qué instalar y cómo descargar el proyecto

Todos los laboratorios se hacen en Grok Build, con el proyecto abierto en tu ordenador. Si tu ordenador lo gestiona el departamento de informática, pásales la primera tabla: es todo lo que hay que pedir.

## 1. Qué hace falta, y para cuándo

| Programa | Para qué | Lo necesitas | Dónde está |
|---|---|---|---|
| Grok Build, la aplicación de escritorio | Trabajar con el agente. La página de descarga todavía la llama Cursor | Sesión 1, laboratorio 1 | https://cursor.com/downloads |
| La cuenta del equipo en Grok Build | Entrar en la aplicación. La da tu empresa | Sesión 1, laboratorio 1 | |
| Git | Guardar cada versión y descargar el proyecto | Sesión 1, laboratorio 1 | https://git-scm.com |
| SDK de .NET 10 | La API | Sesión 2, laboratorio 3 | https://dotnet.microsoft.com/download/dotnet/10.0 |
| Node.js, versión LTS | La pantalla | Sesión 4, laboratorio 7 | https://nodejs.org |
| Una cuenta de GitHub | Publicar tu copia y abrir pull requests. Vale la gratuita | Sesión 6, laboratorio 11 | https://github.com |
| Bugbot y Cloud Agents en esa cuenta | Revisar el pull request y lanzar un agente en la nube. Los activa quien administra la cuenta del equipo | Sesión 6, laboratorio 11 | |

Quien no pueda instalar algo puede seguir la demostración con la hoja del laboratorio delante.

## 2. Instálalo

Grok Build se descarga de https://cursor.com/downloads. Elige la versión de tu sistema y, al abrirla por primera vez, entra con la cuenta del equipo.

El resto, en Windows, es más rápido con `winget`. Abre PowerShell y lanza los que te falten, uno a uno:

```powershell
winget install --id Git.Git -e
winget install --id Microsoft.DotNet.SDK.10 -e
winget install --id OpenJS.NodeJS.LTS -e
```

**Cierra PowerShell y ábrelo otra vez.** Si no, no encuentra los programas nuevos. Después:

```powershell
dotnet dev-certs https --trust
```

Hace que el navegador se fíe de la API cuando la arrancas en tu ordenador: di que sí al aviso de Windows.

## 3. Comprueba que está

| Escribe | Tiene que contestar |
|---|---|
| `git --version` | Un número de versión |
| `dotnet --version` | 10.0.303 o posterior, dentro de la 10 |
| `node --version` | Una versión LTS: v22, v24 o posterior |

## 4. Descarga el proyecto

Clonar es copiar a tu ordenador un proyecto de GitHub con toda su historia. Este es público, así que no hace falta cuenta.

Ve a la carpeta donde guardas tus proyectos. Mejor una que no esté en OneDrive, porque la API y la pantalla crean miles de ficheros pequeños.

```powershell
git clone https://github.com/hispafox/curdev-pedidos.git
```

**Sin Git.** En https://github.com/hispafox/curdev-pedidos pulsa «Code» y «Download ZIP». Trae solo la rama que estés viendo.

## 5. Dos carpetas

Vas a tener dos carpetas, y conviene no mezclarlas.

| Carpeta | Para qué |
|---|---|
| `curdev-pedidos` | La referencia. La abres para comparar con lo tuyo o para seguir desde un paso si te quedas atrás. No se toca |
| `mi-pedidos` | La tuya. Empieza con la documentación y el material, y en ella construyes la aplicación con el agente, laboratorio a laboratorio |

La tuya se crea en el laboratorio 1:

```powershell
git clone https://github.com/hispafox/curdev-pedidos.git mi-pedidos
cd mi-pedidos
git remote remove origin
```

La última línea la desconecta de este repositorio, para que lo que hagas se quede en tu ordenador. En el laboratorio 11 la conectas a un repositorio tuyo de GitHub.

## 6. Cambia de paso

La referencia tiene una rama por paso: cada una trae hecho lo de ese momento. Al clonar estás en `main`, el punto de partida. Para ir a otra, dentro de `curdev-pedidos`:

```powershell
git switch paso-3-skills
```

| Rama | Trae hecho |
|---|---|
| `main` | El material de partida y los laboratorios |
| `paso-1-contexto` | El laboratorio 1 |
| `paso-2-analisis` | El laboratorio 2 |
| `paso-3-skills` | Los laboratorios 3 y 4 |
| `paso-4-equipo` | El laboratorio 5 |
| `paso-5-orquestador` | El laboratorio 6 |
| `paso-6-pantallas` | El laboratorio 7 |
| `paso-7-tarifas` | Los laboratorios 8 y 9 |
| `paso-8-final` | Los laboratorios 10, 11 y 12: la aplicación terminada |

Para traer los últimos cambios de la rama en la que estás:

```powershell
git pull
```

**Si te quedas atrás.** Copia a `mi-pedidos` lo que trae la rama del paso que te falta. Por ejemplo, para seguir en el laboratorio 5 sin haber acabado el 4, desde `mi-pedidos`:

```powershell
git fetch https://github.com/hispafox/curdev-pedidos.git paso-3-skills
git checkout FETCH_HEAD -- .
git commit -m "Traigo el paso 3 de la referencia"
```

## 7. Arranca la aplicación

Cambia a la rama con la aplicación terminada:

```powershell
git switch paso-8-final
```

Hacen falta dos ventanas de PowerShell, las dos en la carpeta del proyecto. En la primera, la API:

```powershell
dotnet run --launch-profile https
```

En la segunda, la pantalla. `npm install` solo hace falta la primera vez:

```powershell
cd frontend
npm install
npm run dev
```

Abre http://localhost:5173. Tiene que salir la lista de pedidos. Para parar, pulsa Ctrl + C en cada ventana.

## Si algo no va

| Qué pasa | Qué hacer |
|---|---|
| «winget» no se reconoce | Instala cada programa desde la dirección de la primera tabla |
| Un programa recién instalado no se reconoce | Cierra PowerShell, ábrelo y prueba otra vez |
| PowerShell dice que la ejecución de scripts está deshabilitada | Escribe `npm.cmd` en lugar de `npm` |
| `dotnet` dice que no encuentra la versión 10.0.303 | Instala el SDK de .NET 10 más reciente. Si ya tenías otro .NET, conviven |
| El navegador avisa de que la conexión no es segura | Lanza `dotnet dev-certs https --trust`, cierra el navegador y ábrelo |
| La pantalla dice que la API no contesta | La primera ventana no está en marcha, o ha dado un error. Míralo ahí |
| El puerto 5001 o el 5173 ya está en uso | La aplicación sigue abierta en otra ventana. Ciérrala |
| `git switch` no te deja cambiar porque has tocado ficheros | `git stash` guarda tus cambios aparte. Para recuperarlos, `git stash pop` |
| Grok Build no deja entrar con la cuenta | La cuenta la gestiona tu empresa: pregunta a quien la administra |
