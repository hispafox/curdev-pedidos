# 🧪 Laboratorio 3 · Las skills de cada capa

Una funcionalidad de esta API toca siete carpetas, y en cada una hay una manera de hacer las cosas: cómo se llama la clase, qué se registra en el arranque, qué prueba lleva. Aquí esas maneras llegan escritas, una skill por capa, y una más que las encadena. Con ellas el agente monta el proyecto y construye la lista y la ficha de pedidos.

> ⏱️ 40 min · **Sesión 2** · **Necesitas:** Grok Build y el SDK de .NET 10 · **Parte de:** tu carpeta del laboratorio 2

## Conceptos que aparecen

| 📘 Concepto | Dónde |
|---|---|
| Cadena de skills | Ejercicio 1 |
| Modo Plan | Ejercicio 2 |
| El encargo | Ejercicio 3 |

## Punto de partida

En tu carpeta tienes `AGENTS.md`, las dos reglas, el análisis y la skill que lo escribe. Todavía no hay código.

**Al acabar tendrás:**

| Sale | Qué es |
|---|---|
| `.cursor/skills/`, diez skills más | Una por capa, la que las encadena, la de las pruebas y la del mensaje de commit |
| `docs/skills-orquestacion.md` | Qué hace cada skill y en qué orden se aplican |
| El proyecto | La API vacía, con su proyecto de pruebas, que compila |
| F-01 y F-02 | La lista y la ficha de pedidos, con sus pruebas en verde |

---

## Ejercicio 1 · Trae las skills y léelas

### Tarea 1.1 · Tráelas de la referencia

```powershell
git fetch https://github.com/hispafox/curdev-pedidos.git paso-3-skills
git checkout FETCH_HEAD -- .cursor/skills docs/skills-orquestacion.md
git commit -m "Las skills de cada capa"
```

→ **Qué esperar:** once carpetas en `.cursor/skills/`. La de `diseno-analisis` se sustituye por la de la referencia; compárala con la tuya antes de seguir, si quieres quedarte con algo.

### Tarea 1.2 · Mira cómo se encadenan

> 📘 **Concepto: cadena de skills.** Cada skill sabe hacer una capa y lee del análisis lo que necesita. Como cada capa usa lo que deja la anterior, el orden es fijo: modelo, DTO, base de datos, lógica, validaciones, servicio, controlador y pruebas. `nueva-feature` no programa nada: lee la petición, decide qué capas toca y aplica sus skills en ese orden.

Abre `docs/skills-orquestacion.md` y mira el diagrama de la sección 2.

### Tarea 1.3 · Abre una skill por dentro

Abre `.cursor/skills/logica-negocio/SKILL.md` y busca:

| Qué buscas | Pregúntate |
|---|---|
| Qué lee del análisis | ¿Qué secciones? |
| Qué hace cuando falta un dato | ¿Para, o lo inventa? |
| Cómo se llaman las clases que crea | ¿Coincide con la sección 3 del análisis? |

🔎 **Por qué una skill por capa.** Si mañana el equipo cambia cómo se escribe un controlador, se cambia un fichero y todas las funcionalidades que vengan después salen con la manera nueva.

---

## Ejercicio 2 · El esqueleto, con un plan primero

> 📘 **Concepto: modo Plan.** El agente lee, pregunta lo que no tiene claro y escribe un plan antes de tocar nada. Tú lo lees, lo corriges y, cuando te convence, le dices que lo haga. Se elige con Shift+Tab o en el selector del panel.

### Tarea 2.1 · Pide el plan

En modo **Plan**:

```
Crea el proyecto vacío según las secciones 2 y 3 de docs/analisis-diseno.md: la solución, el proyecto de la API con sus carpetas y su arranque, y el proyecto de pruebas en Tests/. Mueve material/tarifas/CalculadoraTarifas.cs a Tarifas/ sin cambiarle nada. Todavía ninguna funcionalidad. Tiene que compilar con dotnet build.
```

### Tarea 2.2 · Lee el plan antes de aceptarlo

| Qué miras | Pregúntate |
|---|---|
| Las carpetas | ¿Son las de la sección 3? |
| Los paquetes | ¿Están en la sección 2? Si añade otro, ¿lo dice? |
| El cálculo de tarifas | ¿Lo mueve sin tocarlo? |

Si algo no cuadra, díselo en la misma conversación y que rehaga el plan. Cuando te convenza, acéptalo.

→ **Qué esperar:** `dotnet build` sin errores. El cálculo de tarifas compila sin tocarlo porque el análisis usa los nombres de `material/LEEME.md`.

```powershell
git add -A
git commit -m "El proyecto vacío"
```

---

## Ejercicio 3 · La lista y la ficha, con nueva-feature

> 📘 **Concepto: el encargo.** Lo que le pides al agente, escrito para que no tenga que adivinar: qué funcionalidad, dónde está descrita y cuándo está terminada. Con las skills y el análisis delante, un encargo corto basta, porque el resto ya está escrito.

### Tarea 3.1 · Lánzalo

En modo **Agent**, en una conversación nueva:

```
/nueva-feature F-01 Lista de pedidos y F-02 Ficha del pedido, como las describe docs/analisis-diseno.md. Incluye los datos de ejemplo de la sección 4.
```

Déjalo trabajar. Fíjate en el orden en que va tocando las carpetas.

→ **Qué esperar:** ficheros nuevos en `Models/`, `Dtos/`, `Data/`, `LogicaNegocio/`, `Services/` y `Controllers/`, pruebas en `Tests/`, y al final `dotnet test` en verde sin que te pida permiso, porque está en tu lista.

⚠️ **Error común.** Corregirle a mitad cosas que una skill ya dice. Si algo sale distinto de lo que esperas, espera a que acabe, y si el fallo es de la skill, corrige la skill.

### Tarea 3.2 · Comprueba que se aplicó cada skill

Pregunta en modo Ask:

```
¿Qué skills has aplicado en la conversación anterior, en qué orden, y qué fichero ha salido de cada una?
```

Si te dice que no tiene esa conversación, mira tú el orden en la diferencia: Source Control, o `git status`.

### Tarea 3.3 · Guárdalo

```powershell
git add -A
git commit -m "F-01 y F-02, la lista y la ficha de pedidos"
```

---

## ✅ Cuándo está terminado

- [ ] Hay once skills en `.cursor/skills/`.
- [ ] Sabes en qué orden se aplican y por qué.
- [ ] `dotnet build` compila, con el cálculo de tarifas en `Tarifas/` sin cambios.
- [ ] `dotnet test` pasa, con pruebas de la lógica y de integración.
- [ ] Hay tres commits nuevos.

## Compara con la referencia

Rama `paso-3-skills`: el proyecto entero, con las ocho primeras funcionalidades. Compara tu `LogicaNegocio/PedidoLogica.cs` con el suyo, solo en la lista y la ficha.

## Reto

Abre `.cursor/skills/controlador/SKILL.md` y añade una norma que tu equipo use en sus controladores. Pide otra funcionalidad pequeña con `/nueva-feature` y mira si la cumple.

## Lo que has practicado

Construir por capas con un procedimiento escrito para cada una. **En el laboratorio 4** construyes la confirmación del pedido, que es la funcionalidad con más reglas, y te paras a revisar lo que hace el agente antes de guardarlo.
