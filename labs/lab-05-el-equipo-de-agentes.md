# 🧪 Laboratorio 5 · El equipo de agentes

Hasta ahora una sola conversación planificaba, programaba y revisaba su propio trabajo. Aquí cada uno de esos papeles es un agente con su fichero: el planificador escribe el plan, el desarrollador lo programa con las skills, el verificador lo comprueba sin poder tocarlo, y el orquestador los coordina. Antes de dejarlos trabajar juntos, pruebas a dos de ellos por separado.

> ⏱️ 30 min · **Sesión 3** · **Necesitas:** Grok Build y el SDK de .NET 10 · **Parte de:** tu carpeta del laboratorio 4, con las ocho primeras funcionalidades

## Conceptos que aparecen

| 📘 Concepto | Dónde |
|---|---|
| Subagente | Ejercicio 1 |
| Solo lectura (`readonly`) | Ejercicio 1 |
| Quien construye no verifica | Ejercicio 3 |
| Lo que tiene delante el agente | Ejercicio 2 |

## Punto de partida

Tu carpeta tiene que tener las ocho primeras funcionalidades y 25 pruebas en verde. Si te falta alguna, trae la referencia como dice el apartado «Para seguir» del laboratorio 4.

**Al acabar tendrás:**

| Sale | Qué es |
|---|---|
| `.cursor/agents/`, seis agentes | Los cuatro del ciclo, y fuera de él, el generador de pruebas y el auditor de calidad |
| `docs/ARQUITECTURA-AGENTES.md` | Cómo está montado el equipo y por qué |
| Un plan | El de cancelar un pedido, escrito por el planificador solo |

---

## Ejercicio 1 · Trae el equipo y léelo

### Tarea 1.1 · Tráelo de la referencia

```powershell
git fetch https://github.com/hispafox/curdev-pedidos.git paso-4-equipo
git checkout FETCH_HEAD -- .cursor/agents docs/ARQUITECTURA-AGENTES.md
git commit -m "El equipo de agentes"
```

### Tarea 1.2 · Mira quién hace qué

> 📘 **Concepto: subagente.** Un agente con su propio fichero en `.cursor/agents/`, que el agente principal lanza para una parte del trabajo. Trabaja con su propia conversación, así que lo que lee no llena la tuya, y te devuelve un resultado. Lo lanzas con `/` y su nombre, o lo lanza otro agente.

Abre `docs/ARQUITECTURA-AGENTES.md` por las secciones 1 y 2, y después abre `.cursor/agents/verificador.md`.

> 📘 **Concepto: solo lectura.** En la cabecera de cada agente, `readonly: true` le impide editar ficheros y lanzar órdenes que cambien algo. En Grok Build no hay una lista de herramientas por agente: cada uno hereda las del que lo lanza, y `readonly` es lo único que lo limita.

Rellena:

| Agente | ¿`readonly`? | ¿Toca código? | Qué deja |
|---|---|---|---|
| Orquestador | | | |
| Planificador | | | |
| Desarrollador | | | |
| Verificador | | | |

→ **Qué esperar:** solo el verificador y el auditor llevan `readonly: true`. El planificador no puede llevarlo porque escribe el plan.

🔎 **Por qué solo dos niveles.** El agente principal lanza al orquestador, y el orquestador a los tres especialistas. Un agente lanzado por otro ya no puede lanzar a nadie más. Por eso ninguno de los tres especialistas delega: el equipo cabe justo.

---

## Ejercicio 2 · El planificador, solo

> 📘 **Concepto: lo que tiene delante el agente.** En cada conversación, el agente tiene delante `AGENTS.md`, las reglas que se aplican, lo que tú le das con `@` y lo que él encuentra buscando en el proyecto. La búsqueda se hace con un índice que vive en tu ordenador; lo que lee de un fichero, eso sí, va al modelo en la petición.

### Tarea 2.1 · Pídele un plan

En modo **Agent**, en una conversación nueva:

```
/planificador F-09 Cancelar, de @docs/app/pedidos.md. Escribe el plan en docs/plan-cancelar-pedido.md.
```

→ **Qué esperar:** un plan con diez secciones, de «Resumen» a «Skills a invocar».

### Tarea 2.2 · Léelo contra el documento funcional

| Qué buscas en el plan | Qué dice el documento funcional |
|---|---|
| Desde qué estados se puede cancelar | RN-07: pendiente o confirmado, nunca uno que ya ha salido |
| Qué pasa si el pedido ya estaba confirmado | RN-07: se emite su rectificativa |
| El motivo | RN-07: obligatorio, de 500 caracteres como mucho |
| La migración | Si añade campos al pedido, tiene que haberla |
| Las skills que invocará | La sección 10 |

---

## Ejercicio 3 · El verificador, sin poder tocar nada

> 📘 **Concepto: quien construye no verifica.** El que ha escrito el código cree que está bien, porque lo ha escrito pensando que lo estaba. Un segundo agente, con su propia conversación y sin poder editar, lo mira con ojos que no han visto el trabajo.

### Tarea 3.1 · Que verifique un plan sin hacer

```
/verificador verifica docs/plan-cancelar-pedido.md
```

→ **Qué esperar:** **REVISAR**, con la lista de lo que falta: no hay endpoint, ni migración, ni pruebas. No arregla nada, porque no puede.

⚠️ **Error común.** Pensar que ha fallado. Ha hecho exactamente su trabajo: comparar el plan con el código y decir qué no se cumple.

### Tarea 3.2 · Deja la carpeta limpia

El plan lo volverá a escribir el orquestador en el laboratorio 6. Bórralo sin guardarlo:

```powershell
Remove-Item docs/plan-cancelar-pedido.md
git status
```

→ **Qué esperar:** nada pendiente.

---

## ✅ Cuándo está terminado

- [ ] Hay seis agentes en `.cursor/agents/`.
- [ ] La tabla dice bien quién es de solo lectura.
- [ ] Sabes por qué el equipo tiene dos niveles.
- [ ] Has leído el plan del planificador contra el documento funcional.
- [ ] El verificador ha dicho REVISAR y has entendido por qué.

## Compara con la referencia

Rama `paso-4-equipo`: los seis agentes y el documento del equipo. La rama `paso-5-orquestador` trae el plan de cancelar que escribió el planificador de la referencia: compáralo con el tuyo antes de borrarlo, si quieres.

## Reto

Lanza `/auditor-calidad` sobre la lógica del pedido. Es de solo lectura y está fuera del ciclo. ¿Qué te dice que el verificador no miraba?

## Lo que has practicado

Probar a cada agente por separado antes de dejarlos trabajar juntos. **En el laboratorio 6** les das una sola orden, cancelar un pedido, y el orquestador lleva el trabajo hasta el commit.
