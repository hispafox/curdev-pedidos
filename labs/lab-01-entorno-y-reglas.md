# 🧪 Laboratorio 1 · El entorno, AGENTS.md y dos reglas

El agente sabe programar, pero todavía no sabe cómo trabaja tu equipo. En este laboratorio dejas la herramienta preparada, creas tu carpeta del proyecto y le escribes al agente las normas del equipo. Para ver qué cambian, le haces la misma pregunta dos veces: antes de escribirlas y después.

> ⏱️ 50 min · **Sesión 1** · **Necesitas:** Grok Build con la cuenta del equipo, y Git · **Parte de:** `main`

## Conceptos que aparecen

| 📘 Concepto | Dónde |
|---|---|
| Modo de privacidad | Ejercicio 1 |
| Modos de ejecución y lista de permitidos | Ejercicio 1 |
| Modo Ask | Ejercicio 3 |
| `AGENTS.md` | Ejercicio 4 |
| Regla de proyecto | Ejercicio 4 |

## Punto de partida

| Entra | Qué es |
|---|---|
| `docs/app/pedidos.md` | Qué tiene que hacer la aplicación: nueve funcionalidades, de F-01 a F-09, y sus reglas de negocio, de RN-01 en adelante |
| `material/tarifas/CalculadoraTarifas.cs` | El cálculo del total que se usaba en el sistema anterior. No tiene pruebas |
| Lo que mira el compañero que revisa los pull requests | Siete puntos, en el ejercicio 4 |

**Al acabar tendrás:**

| Sale | Qué es |
|---|---|
| `mi-pedidos` | Tu carpeta, donde construirás la aplicación laboratorio a laboratorio |
| `AGENTS.md` | Las normas del proyecto |
| `.cursor/rules/arquitectura-capas.mdc` y `definicion-de-terminado.mdc` | Las dos reglas |
| La tabla de comparación | Lo que cambia en la respuesta del agente cuando tiene las normas delante |

---

## Ejercicio 1 · Prepara la herramienta

Tres ajustes que se hacen una vez, antes de abrir ningún proyecto.

### Tarea 1.1 · Trae tu configuración de Visual Studio Code

Si vienes de Visual Studio Code, abre Settings con Ctrl+Shift+J y entra en General › Account › **VS Code Import**. Se trae tus extensiones, tus temas, tus ajustes y tus atajos.

→ **Qué esperar:** el editor con tu tema y tus extensiones. La importación sustituye la configuración que hubiera, así que hazla antes de tocar nada más.

### Tarea 1.2 · Comprueba el modo de privacidad

> 📘 **Concepto: modo de privacidad.** Con él activado, tu código no se usa para entrenar modelos, ni los de la herramienta ni los de los proveedores. En los planes de equipo viene activado, y quien administra el equipo puede imponerlo. Sus excepciones se ven en la sesión 5.

Abre Settings › General y busca **Privacy Mode**.

→ **Qué esperar:** activado. Si lo ves desactivado, avisa antes de abrir el código de tu equipo. Los pedidos de este proyecto son inventados, pero la costumbre de mirarlo se coge aquí.

### Tarea 1.3 · Decide qué ejecuta el agente sin preguntarte

> 📘 **Concepto: modos de ejecución.** El agente lanza comandos en el terminal para compilar o pasar las pruebas. **Auto-review** deja pasar lo que está en la lista de permitidos, aísla lo que puede y pasa el resto a un clasificador. **Allowlist** ejecuta solo lo de la lista. **Run Everything** lo ejecuta todo. La documentación avisa de que Auto-review no es una barrera de seguridad, y por eso la lista se deja corta.

Abre Settings › Agents › **Approvals & Execution**. Deja el modo que use tu equipo, Auto-review o Allowlist, y pon en la lista estos tres comandos:

```
dotnet build
dotnet test
npm run build
```

🔎 **Por qué estos tres.** Son los que el agente necesita para comprobar su trabajo en este proyecto: compilar la API, pasar las pruebas y compilar la pantalla. Ninguno borra, publica ni despliega. Hoy no hay código que compilar; los usará desde el laboratorio 3.

---

## Ejercicio 2 · Tu carpeta del proyecto

### Tarea 2.1 · Créala

En la carpeta donde guardas tus proyectos:

```powershell
git clone https://github.com/hispafox/curdev-pedidos.git mi-pedidos
cd mi-pedidos
git remote remove origin
```

La última línea la desconecta del repositorio del curso: lo que hagas se queda en tu ordenador.

### Tarea 2.2 · Ábrela y mira qué hay

Abre `mi-pedidos` en Grok Build. Abre `docs/app/pedidos.md` y lee las funcionalidades y el diagrama de estados.

→ **Qué esperar:** documentación, material y laboratorios. No hay código, ni `AGENTS.md`, ni carpeta `.cursor`. El agente no sabe nada de cómo trabaja este equipo.

---

## Ejercicio 3 · Una pregunta, sin normas

> 📘 **Concepto: modo Ask.** El agente lee y contesta, pero no cambia ningún fichero. Se elige en el selector del panel o con Shift+Tab. Es el modo para preguntar por un proyecto sin miedo a que lo toque.

### Tarea 3.1 · Pregunta

Abre el panel con Ctrl+I, pon el modo **Ask** y pega esto tal cual. Lo repetirás en el ejercicio 5, así que no cambies ni una palabra:

```
Vamos a construir esta aplicación en .NET. Sin cambiar nada: ¿cómo harías F-04 Confirmar? Dime en qué carpetas iría cada parte, qué pruebas escribirías y qué comprobarías antes de darlo por terminado.
```

### Tarea 3.2 · Anota lo que decide solo

Copia esta tabla y rellena la columna «Sin normas»:

| Qué miras | Sin normas | Con normas |
|---|---|---|
| ¿Dónde pone la regla de que solo se confirma un pedido pendiente? | | |
| ¿Qué hace cuando esa regla no se cumple: excepción, código HTTP, mensaje? | | |
| ¿De dónde saca la fecha de la factura? | | |
| ¿Qué pruebas propone, y de qué tipo? | | |
| ¿Qué hace con `material/tarifas/CalculadoraTarifas.cs`? | | |
| ¿Qué comprueba antes de darlo por terminado? | | |

---

## Ejercicio 4 · Escribe AGENTS.md y dos reglas

> 📘 **Concepto: `AGENTS.md`.** Un fichero de markdown en la raíz del repositorio que el agente lee en cada conversación. No lleva cabecera, y lo entienden también otros agentes de código. Es el sitio de lo general: qué es el proyecto, cómo se compila y se prueba, las convenciones y los límites.

### Tarea 4.1 · Lee lo que mira el compañero que revisa

Esto es lo que mira en cada pull request de este proyecto:

1. La lógica va en `LogicaNegocio/`. El controlador recibe el DTO, llama al servicio y traduce el resultado a HTTP.
2. Una entidad nunca sale por la API: sale un DTO.
3. Un endpoint lleva una prueba de integración por cada respuesta posible: la correcta, la entrada no válida, el recurso que no existe y la regla incumplida.
4. Una regla de negocio que no se cumple se lanza como `ReglaNegocioException`, y la API la convierte en un 409.
5. La hora se pide al `TimeProvider` inyectado, nunca a `DateTime.Now`, para que las pruebas puedan fijarla.
6. `Migrations/` no se edita a mano, y el cálculo de tarifas no se toca sin escribir antes sus pruebas.
7. Nadie pide revisión sin `dotnet test` en verde.

### Tarea 4.2 · Escribe AGENTS.md

Crea `AGENTS.md` en la raíz con estos apartados:

```markdown
# Pedidos

## Qué es

## Dónde está cada cosa

## Cómo se trabaja

## Convenciones

## Límites
```

En «Dónde está cada cosa» van los dos documentos y el material. Los puntos 5 y 6 de la lista caben aquí: uno es una convención y el otro, un límite. Si una norma no se ve a simple vista, añádele su porqué, como en «para que las pruebas puedan fijarla». El porqué le sirve al agente cuando llega a un caso que la línea no nombra.

### Tarea 4.3 · Escribe las dos reglas

> 📘 **Concepto: regla de proyecto.** Un fichero `.mdc` dentro de `.cursor/rules/`. Lleva una cabecera que dice cuándo se aplica y, debajo, la norma. Sirve para lo que pide más detalle que una línea de `AGENTS.md`. Un `.md` sin cabecera en esa carpeta no se aplica.

Crea estas dos, las dos siempre activas:

| Fichero | Qué recoge | De la lista |
|---|---|---|
| `arquitectura-capas.mdc` | Qué hace cada capa y en qué orden se llaman | Puntos 1, 2 y 4 |
| `definicion-de-terminado.mdc` | Lo que cumple un cambio para darlo por terminado | Puntos 3 y 7 |

Esta es la cabecera de la primera:

```markdown
---
description: Qué hace cada capa de la API y en qué orden se llaman
alwaysApply: true
---
```

Puedes escribirlas a mano o pedírselas al agente con `/create-rule`. Si se las pides, lee cada línea antes de guardarla.

→ **Qué esperar:** las dos aparecen en Customize › Rules.

### Tarea 4.4 · Guárdalo

```powershell
git add AGENTS.md .cursor/rules
git commit -m "AGENTS.md y dos reglas de proyecto"
```

---

## Ejercicio 5 · La misma pregunta, con normas

### Tarea 5.1 · Pregunta otra vez

Abre una conversación **nueva**, en modo Ask, y pega la pregunta del ejercicio 3 palabra por palabra.

⚠️ **Error común.** Repetirla en la misma conversación. Lo que se ha hablado en una conversación sigue delante del agente mientras dura, y entonces ya conoce su primera respuesta.

### Tarea 5.2 · Rellena la otra columna

→ **Qué esperar:** la regla del pendiente en `LogicaNegocio/` con `ReglaNegocioException` y un 409, la fecha pedida al `TimeProvider`, pruebas de la lógica y de integración, y `dotnet test` antes de terminar. Donde las columnas no coincidan, busca qué línea de tus normas explica la diferencia. Si en una fila salen igual, piensa si a tu norma le falta algo.

---

## Ejercicio 6 · Las normas de tu equipo, entre todos

15 minutos, en grupo.

1. Escribe en el chat de la clase una cosa que en tu equipo se mira siempre en una revisión. Una sola, concreta y con su porqué.
2. Entre todos se eligen las que entrarían en el `AGENTS.md` del equipo: las que cumple todo el mundo y se pueden comprobar en el código.
3. Guárdalas. En la sesión 6 vuelven, cuando se escriba la política del equipo.

---

## ✅ Cuándo está terminado

- [ ] El modo de privacidad está activado.
- [ ] La lista de permitidos tiene tres comandos, y ninguno borra, publica ni despliega.
- [ ] `AGENTS.md` tiene sus apartados, y cada línea dice algo comprobable.
- [ ] Las dos reglas son `.mdc`, están en `.cursor/rules/` y aparecen en Customize › Rules.
- [ ] La tabla tiene las dos columnas, y cada diferencia lleva al lado la norma que la explica.

## Compara con la referencia

Rama `paso-1-contexto`: `AGENTS.md` y las dos reglas. No tiene que salir igual. Fíjate en lo que trae y a lo tuyo le falta, y decide si lo quieres.

## Reto

Pídele al agente, en modo Ask, que te diga qué línea de tu `AGENTS.md` no podría comprobar nadie mirando el código. Reescríbela o quítala.

## Lo que has practicado

Escribir una vez lo que antes repetías en cada conversación. **En el laboratorio 2** el agente escribe el análisis técnico de la aplicación, y lo hace siguiendo una skill que creas tú.
