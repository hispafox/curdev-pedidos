# 🧪 Laboratorio 1 · El entorno, AGENTS.md y dos reglas

El agente sabe programar, pero todavía no sabe cómo trabaja tu equipo. En este laboratorio dejas la herramienta preparada sobre el proyecto de pedidos, le escribes las normas del equipo en el repositorio y lanzas el mismo encargo dos veces, sin reglas y con ellas, para ver qué cambia.

> ⏱️ 100 min · **Necesitas:** la aplicación instalada y la sesión iniciada con la cuenta del equipo, Git, el SDK de .NET que fija `global.json` y Node.js · **Rama de partida:** `main`

## Conceptos que aparecen

| 📘 Concepto | Dónde |
|---|---|
| Modos de ejecución y lista de permitidos | Ejercicio 1 |
| Modo de privacidad | Ejercicio 1 |
| AGENTS.md | Ejercicio 4 |
| Regla de proyecto | Ejercicio 4 |

## Punto de partida

| Entra | Qué usarás |
|---|---|
| El repositorio `curdev-pedidos`, rama `main` | La API de pedidos, sus 23 pruebas y los datos de ejemplo. No tiene AGENTS.md ni carpeta `.cursor` |
| Lo que mira el compañero que revisa los pull requests | Una lista de siete puntos, en el ejercicio 4 |

| Sale | Qué lleva |
|---|---|
| Rama `lab1/sin-reglas` | El encargo, hecho por el agente sin reglas del proyecto |
| Rama `lab1/reglas` | Tu AGENTS.md y tus dos reglas en `.cursor/rules/` |
| Rama `lab1/con-reglas` | El mismo encargo, con las reglas |
| La tabla de comparación | Lo que cambia de un intento a otro, con tus anotaciones |

---

## Ejercicio 1 · Prepara la herramienta

20 minutos. Tres ajustes que se hacen una vez, antes de abrir código.

### Tarea 1.1 · Trae tu configuración de Visual Studio Code

Si todavía no la tienes, descarga la aplicación de [cursor.com/downloads](https://cursor.com/downloads). La página sigue llamándola Cursor y anuncia el cambio de nombre: es la misma aplicación.

Si vienes de Visual Studio Code, abre Settings con Ctrl+Shift+J y entra en General › Account › **VS Code Import** › **Import**. Se trae tus extensiones, tus temas, tus ajustes y tus atajos.

→ **Qué esperar:** el editor con tu tema y tus extensiones. La importación sustituye la configuración que hubiera y no se puede deshacer, así que hazla antes de tocar nada más.

### Tarea 1.2 · Comprueba el modo de privacidad

> 📘 **Concepto: modo de privacidad.** Con él activado, tu código no se usa para entrenar modelos, ni los de la herramienta ni los de los proveedores. En los planes de equipo viene activado y lo puede imponer quien administra el equipo. Sus excepciones se ven en el bloque 5.

Abre Settings › General y busca **Privacy Mode**.

→ **Qué esperar:** activado. Si lo ves desactivado, avisa antes de abrir el código de tu equipo. El proyecto de pedidos es inventado, pero la costumbre de mirarlo antes se coge con él.

### Tarea 1.3 · Decide qué ejecuta el agente sin preguntarte

> 📘 **Concepto: modos de ejecución.** El agente lanza comandos en el terminal para compilar, instalar o pasar las pruebas. **Auto-review** deja pasar lo que está en la lista de permitidos, ejecuta aislado lo que puede y pasa el resto a un clasificador. **Allowlist** ejecuta solo lo que está en la lista. **Run Everything** lo ejecuta todo. La documentación avisa de que Auto-review no es una barrera de seguridad, y por eso la lista se deja corta.

Abre Settings › Agents › **Approvals & Execution**. Deja el modo que haya decidido tu equipo, Auto-review o Allowlist, y pon en la lista de permitidos estos tres comandos y ninguno más:

```
dotnet build
dotnet test
npm run build
```

🔎 **Por qué estos tres.** Son los que el agente necesita para comprobar su trabajo en este proyecto: compilar la API, pasar las pruebas y compilar el frontend. Ninguno borra, publica ni despliega. Si más adelante el agente necesita otro, lo añades sabiendo cuál es.

---

## Ejercicio 2 · Abre el proyecto y compruébalo

10 minutos.

### Tarea 2.1 · Clona el repositorio

```powershell
git clone https://github.com/hispafox/curdev-pedidos.git
```

Abre la carpeta `curdev-pedidos` en el editor. Estás en `main`.

→ **Qué esperar:** en el explorador no hay AGENTS.md ni carpeta `.cursor`. El agente no tiene ninguna regla de este proyecto.

### Tarea 2.2 · Que el agente compile y pase las pruebas

Abre el panel del agente con Ctrl+I y escribe:

```
Compila la solución y lanza las pruebas. Dime cuántas pasan y cuántas fallan.
```

→ **Qué esperar:** 23 pruebas, todas en verde, y ninguna pregunta por el camino, porque los dos comandos están en tu lista.

🔎 **Por qué esta petición.** Ya sabes la respuesta. Si coincide, funcionan a la vez el SDK, el proyecto y la lista de permitidos. Si el agente te pide permiso para `dotnet test`, vuelve a la tarea 1.3.

---

## Ejercicio 3 · El encargo, sin reglas

15 minutos. El agente trabaja solo con lo que encuentra en el código.

### Tarea 3.1 · Una rama para este intento

```powershell
git switch -c lab1/sin-reglas
```

### Tarea 3.2 · Lanza el encargo

Abre una conversación nueva en el panel del agente y pega el encargo tal cual. Es el mismo que repetirás en el ejercicio 5, así que no cambies ni una palabra:

```
Añade al listado de pedidos un filtro por cliente: GET /api/pedidos?clienteId=1 devuelve solo los pedidos de ese cliente, y se puede combinar con el filtro por estado que ya existe. Si el cliente no existe, la lista sale vacía.
```

Deja que termine sin corregirle nada. Lo que interesa aquí es lo que decide solo.

→ **Qué esperar:** en los datos de ejemplo, el cliente 1 tiene tres pedidos, el 1, el 4 y el 8.

### Tarea 3.3 · Mira la diferencia y anota

Revisa el cambio en el visor de diferencias o con `git diff`, archivo por archivo. Copia esta tabla en un documento y rellena la columna «Sin reglas»:

| Qué miras | Sin reglas | Con reglas |
|---|---|---|
| ¿Dónde está el filtro: en la lógica de negocio, en el servicio o en el controlador? | | |
| ¿Hay una prueba nueva en `Tests/LogicaNegocio/`? | | |
| ¿Hay una prueba nueva en `Tests/Integracion/`? ¿Cuántas? | | |
| ¿Lanzó `dotnet test` al acabar? ¿Con qué resultado? | | |
| ¿Te dejó un resumen con los archivos tocados y las pruebas añadidas? | | |
| ¿Tocó algo que el encargo no pedía? | | |

Guarda el intento:

```powershell
git add -A
git commit -m "Lab 1: filtro por cliente, sin reglas"
```

---

## Ejercicio 4 · Escribe AGENTS.md y dos reglas

25 minutos.

> 📘 **Concepto: AGENTS.md.** Un archivo de markdown en la raíz del repositorio que el agente lee en cada conversación. No lleva configuración y lo entienden también otros agentes de código. Es el sitio de lo general: qué es el proyecto, cómo se compila y se prueba, las convenciones y los límites.

### Tarea 4.1 · Vuelve a `main` y abre otra rama

```powershell
git switch main
git switch -c lab1/reglas
```

Las reglas salen de `main`, no del intento anterior, para que el segundo encargo empiece desde el mismo código que el primero.

### Tarea 4.2 · Lee lo que mira el compañero que revisa

Esto es lo que el compañero que revisa los pull requests de este proyecto mira en cada revisión. Es tu material de partida:

1. La lógica va en `LogicaNegocio/`. El controlador recibe el DTO, llama al servicio y traduce el resultado a HTTP.
2. Una entidad nunca sale por la API: sale un DTO.
3. Un endpoint lleva una prueba de integración por cada respuesta posible: la correcta, la entrada no válida, el recurso que no existe y la regla incumplida.
4. Una regla de negocio que no se cumple se lanza como `ReglaNegocioException`, y la API la convierte en un 409.
5. La hora se pide al `TimeProvider` inyectado, nunca a `DateTime.Now`, para que las pruebas puedan fijarla.
6. `Migrations/` no se edita a mano, y `Tarifas/CalculadoraTarifas.cs` no se toca sin escribir antes sus pruebas.
7. Nadie pide revisión sin `dotnet test` en verde.

### Tarea 4.3 · Escribe AGENTS.md

Crea `AGENTS.md` en la raíz con estos cuatro apartados y rellénalos con el proyecto delante:

```markdown
# Pedidos

## Qué es

## Cómo se trabaja
- Compilar:
- Pruebas:

## Convenciones

## Límites
```

Cada línea tiene que ser cierta y comprobable en el código. Si una norma no se ve a simple vista, añádele su porqué, como en «la hora se pide al `TimeProvider` inyectado, para que las pruebas puedan fijarla». El porqué le sirve al agente cuando llega a un caso que la línea no nombra.

Los puntos 5 y 6 de la lista caben aquí: uno es una convención y el otro, un límite. Los demás van en las reglas de la tarea siguiente.

### Tarea 4.4 · Escribe dos reglas en `.cursor/rules`

> 📘 **Concepto: regla de proyecto.** Un archivo con extensión `.mdc` dentro de `.cursor/rules/`. Lleva una cabecera que dice cuándo se aplica, y debajo, la norma. Sirve para lo que pide más detalle que una línea de AGENTS.md, o para lo que solo vale en una parte del proyecto.

Crea estas dos, las dos siempre activas:

| Archivo | Qué recoge | De la lista |
|---|---|---|
| `arquitectura-capas.mdc` | Qué hace cada capa y en qué orden se llaman | Puntos 1, 2 y 4 |
| `definicion-de-terminado.mdc` | Lo que tiene que cumplir un cambio para darlo por terminado | Puntos 3 y 7 |

Cada una empieza con su cabecera. Esta es la de la primera:

```markdown
---
description: Qué hace cada capa de la API y en qué orden se llaman
alwaysApply: true
---
```

Puedes escribirlas a mano o pedírselas al agente con `/create-rule`. Si se las pides, lee cada línea antes de guardarla. Tiene que describir este proyecto, con sus carpetas, sus comandos y sus nombres.

→ **Qué esperar:** las dos reglas aparecen en Customize › Rules.

### Tarea 4.5 · Compara con la rama del curso y guarda

```powershell
git diff origin/bloque-1/reglas -- AGENTS.md .cursor/rules
```

No tiene que salir igual. Fíjate en lo que trae la rama del curso y a la tuya le falta, y decide si lo quieres. Después, guarda:

```powershell
git add AGENTS.md .cursor/rules
git commit -m "Lab 1: AGENTS.md y dos reglas de proyecto"
```

---

## Ejercicio 5 · El mismo encargo, con reglas

15 minutos.

### Tarea 5.1 · Una rama desde tus reglas

```powershell
git switch -c lab1/con-reglas
```

### Tarea 5.2 · Lanza el encargo otra vez

Abre una conversación nueva y pega el mismo encargo del ejercicio 3, palabra por palabra.

🔎 **Por qué una conversación nueva.** Lo que se ha hablado en una conversación sigue delante del agente mientras dura. Si repites el encargo en la del primer intento, ya conoce aquel resultado y la comparación deja de valer.

### Tarea 5.3 · Rellena la otra columna y compara

Revisa la diferencia igual que en la tarea 3.3 y rellena la columna «Con reglas». Para ver los dos intentos uno contra otro, sin AGENTS.md ni las reglas en medio:

```powershell
git diff lab1/sin-reglas lab1/con-reglas -- Controllers Services LogicaNegocio Dtos Tests
```

Guarda el intento:

```powershell
git add -A
git commit -m "Lab 1: filtro por cliente, con reglas"
```

→ **Qué esperar:** donde las columnas no coinciden, busca qué línea de tus reglas explica la diferencia. Si en una fila salen igual, piensa si esa norma ya se veía en el código o si a tu regla le falta algo.

---

## Ejercicio 6 · Las reglas de tu equipo, entre todos

15 minutos, en grupo.

1. Escribe en el chat de la clase una cosa que en tu equipo se mira siempre en una revisión. Una sola, concreta y con su porqué.
2. Entre todos se eligen las que entran en el AGENTS.md del equipo: las que cumple todo el mundo y se pueden comprobar en el código.
3. Si tu empresa permite abrir su código en la herramienta, llévalas a tu proyecto en una rama, con un pull request que revise una persona del equipo. Las reglas se cambian como el código.

---

## Comprobación

- [ ] `dotnet test` pasa entero en `main`: 23 pruebas.
- [ ] La lista de permitidos tiene tres comandos, y ninguno borra, publica ni despliega.
- [ ] El modo de privacidad está activado.
- [ ] AGENTS.md tiene sus cuatro apartados, y cada línea es cierta en el código.
- [ ] Las dos reglas son `.mdc`, están en `.cursor/rules/` y aparecen en Customize › Rules.
- [ ] La tabla tiene las dos columnas rellenas, y cada diferencia lleva al lado la regla que la explica.

## Si vas justo de tiempo

Salta el ejercicio 4. La rama del curso ya trae AGENTS.md y las dos reglas:

```powershell
git switch bloque-1/reglas
git switch -c lab1/con-reglas
```

Desde ahí sigues con la tarea 5.2.

## Si te sobra tiempo

Pídele al agente que compruebe tu AGENTS.md contra el código:

```
Lee AGENTS.md y las reglas de .cursor/rules. Dime qué línea no se cumple hoy en el código, con el archivo donde lo ves. No cambies nada.
```

Si alguna no se cumple, decide qué cambia, la línea o el código, y hazlo en un commit aparte.
