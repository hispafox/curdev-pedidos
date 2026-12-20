# 🧪 Laboratorio 2 · El análisis y tu primera skill

Entre el documento funcional y el código falta un paso: decidir cómo se construye. Qué tablas, qué rutas, en qué clase se cumple cada regla. Aquí lo escribe el agente, en `docs/analisis-diseno.md`, siguiendo una skill que creas tú. Ese documento será la fuente de verdad de todo lo que venga después.

> ⏱️ 50 min · **Sesión 1** · **Necesitas:** Grok Build · **Parte de:** tu carpeta del laboratorio 1

## Conceptos que aparecen

| 📘 Concepto | Dónde |
|---|---|
| Fuente de verdad | Punto de partida |
| Skill | Ejercicio 1 |
| Referencias con `@` | Ejercicio 2 |

## Punto de partida

> 📘 **Concepto: fuente de verdad.** El documento del que se sacan los nombres, los campos y las rutas del código. Si el código y el análisis no dicen lo mismo, se corrige primero el análisis y después el código, nunca al revés. Así, quien llegue mañana al proyecto lee un documento y no doscientos ficheros.

En tu carpeta tienes `AGENTS.md`, las dos reglas, el documento funcional y el material.

**Al acabar tendrás:**

| Sale | Qué es |
|---|---|
| `.cursor/skills/diseno-analisis/SKILL.md` | Tu primera skill |
| `docs/analisis-diseno.md` | El análisis técnico, con nueve secciones |

---

## Ejercicio 1 · Crea la skill

> 📘 **Concepto: skill.** Las instrucciones de una tarea, guardadas en una carpeta con un fichero `SKILL.md`. El agente lee siempre su nombre y su descripción, y el resto solo cuando la tarea encaja con ella. También la puedes lanzar tú con `/` y su nombre.

```mermaid
flowchart TD
    P[Pides algo] --> Q{¿Encaja con la<br/>descripción de alguna?}
    Q -- Sí --> L[Lee el SKILL.md entero]
    L --> T[Hace la tarea con esos pasos]
    Q -- No --> N[Contesta como siempre]
    H[La lanzas tú<br/>/diseno-analisis] --> L
```

### Tarea 1.1 · Pídesela

En modo **Agent**, escribe:

```
/create-skill Crea la skill diseno-analisis de este proyecto. Escribe docs/analisis-diseno.md a partir del documento funcional.

Lee, en este orden: docs/app/pedidos.md, AGENTS.md con .cursor/rules/, y material/LEEME.md, que obliga a mantener algunos nombres.

El análisis lleva nueve secciones: 1 Objetivo, 2 Stack, 3 Arquitectura de capas, 4 Modelo de datos, 5 Endpoints, 6 Dónde se cumple cada regla, 7 Decisiones, 8 Plan de pruebas y 9 Preguntas abiertas.

Cada F-xx y cada RN-xx tiene que aparecer en el análisis. Si algo no se entiende o dos reglas se contradicen, para y pregunta; lo que el documento funcional no decide va a Preguntas abiertas. No escribe código.

No la uses todavía. Enséñame el SKILL.md.
```

→ **Qué esperar:** una carpeta nueva, `.cursor/skills/diseno-analisis/`, con su `SKILL.md`.

### Tarea 1.2 · Léela antes de usarla

| Parte | Pregúntate |
|---|---|
| `description` | ¿Dice cuándo hay que usarla, o solo lo que hace? |
| Lo que lee | ¿Están los tres ficheros, en ese orden? |
| Lo que escribe | ¿Están las nueve secciones? |
| Lo que hace si le falta algo | ¿Para y pregunta, o lo rellena? |

🔎 **Por qué importa la descripción.** Es lo único que el agente lee antes de decidir si la usa. «Escribe el análisis» no le dice cuándo. «Úsala cuando haya que hacer el análisis o ponerlo al día después de un cambio en `docs/app/`», sí.

---

## Ejercicio 2 · Úsala

### Tarea 2.1 · Lánzala

```
/diseno-analisis
```

→ **Qué esperar:** `docs/analisis-diseno.md` con las nueve secciones, y al final un resumen con las preguntas abiertas. Si te pregunta algo, contesta: es la skill haciendo su trabajo.

### Tarea 2.2 · Comprueba tres cosas

| Qué miras | Dónde |
|---|---|
| Las clases `Pedido`, `LineaPedido` y `Cliente`, con `TipoCliente` y `Zona`, se llaman así | Sección 4. Las usa el cálculo de tarifas, que tiene que compilar sin tocarlo |
| Las nueve funcionalidades tienen su ruta | Sección 5 |
| RN-13 y RN-14 dicen en qué clase se cumplen | Sección 6 |

> 📘 **Concepto: referencias con `@`.** Escribir `@` y el nombre de un fichero lo pone delante del agente, sin que tenga que buscarlo.

Para la última, pregunta en modo Ask:

```
Compara @docs/app/pedidos.md con @docs/analisis-diseno.md. ¿Falta alguna F-xx o alguna RN-xx en el análisis? No cambies nada.
```

💡 **Pista.** Si falta algo, no lo arregles en la conversación. Corrige la skill: «Añade un paso al final que compruebe que están todas las F-xx y RN-xx». Así queda arreglado para la próxima vez.

### Tarea 2.3 · Guárdalo

```powershell
git add .cursor/skills docs/analisis-diseno.md
git commit -m "El análisis técnico y la skill que lo escribe"
```

---

## ✅ Cuándo está terminado

- [ ] La `description` de la skill dice cuándo se usa.
- [ ] El análisis tiene las nueve secciones.
- [ ] Los cinco nombres que usa el cálculo de tarifas son los de `material/LEEME.md`.
- [ ] Están todas las funcionalidades y todas las reglas.
- [ ] Has leído las preguntas abiertas.

## Compara con la referencia

Rama `paso-2-analisis`: la skill y el análisis. Mira sobre todo las secciones 4, 5 y 6.

⚠️ **Antes de seguir.** Desde el laboratorio 3, las skills de cada capa leen los nombres del análisis, y sus pasos están escritos con los de la referencia. Si tu análisis llama distinto a una clase o a una ruta, trae el de la referencia para que todo encaje:

```powershell
git fetch https://github.com/hispafox/curdev-pedidos.git paso-2-analisis
git checkout FETCH_HEAD -- docs/analisis-diseno.md
git commit -m "El análisis de la referencia"
```

## Reto

Cambia una regla en `docs/app/pedidos.md`, por ejemplo el plazo de devolución, y vuelve a lanzar `/diseno-analisis`. ¿Pone al día solo lo que toca? Deshaz el cambio al acabar con `git restore docs/app/pedidos.md docs/analisis-diseno.md`.

## Lo que has practicado

Escribir un procedimiento una vez para que el agente lo repita igual. **En el laboratorio 3** llegan siete skills más, una por capa del código, y una que las encadena para construir una funcionalidad entera.
