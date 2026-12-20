# 🧪 Laboratorio 12 · La política del equipo

Durante el curso se han decidido muchas cosas sin escribirlas en un solo sitio: qué ejecuta el agente sin preguntar, qué no lee, cómo entra un cambio, quién toca los ficheros que le dan contexto. Aquí las escribes con tu grupo en una página, `docs/politica-equipo.md`, para que mañana la cumpla también quien no ha venido al curso.

> ⏱️ 35 min, en grupo · **Sesión 6** · **Necesitas:** Grok Build · **Parte de:** tu repositorio del laboratorio 11

## Conceptos que aparecen

| 📘 Concepto | Dónde |
|---|---|
| Política del equipo | Punto de partida |
| Agentes en la nube | Ejercicio 2 |

## Punto de partida

> 📘 **Concepto: política del equipo.** Lo que el equipo acuerda sobre cómo trabaja con agentes, escrito en el repositorio y cambiado como el código, con un pull request. Cada punto dice dónde se configura o dónde está escrito, para que se pueda comprobar.

Ten a mano:

| Qué | De dónde |
|---|---|
| Las normas que propuso cada uno | El ejercicio 6 del laboratorio 1 |
| La tabla de riesgos | El ejercicio 4 del laboratorio 10 |
| Los ficheros que escribiste para el agente | `AGENTS.md`, `.cursor/rules/`, `.cursor/skills/`, `.cursor/agents/` y `.cursor/BUGBOT.md` |

**Al acabar tendrás:**

| Sale | Qué es |
|---|---|
| `docs/politica-equipo.md` | La política, en cuatro apartados |
| Un pull request | Con la política, revisado por otra persona del grupo |

---

## Ejercicio 1 · Los cuatro apartados

Reparte los apartados con tu grupo, uno o dos por persona. Escribe el tuyo, léelo en voz alta y ajústalo con lo que digan los demás.

| Apartado | Qué decide |
|---|---|
| Permisos del agente | El modo de ejecución, lo que nunca se usa en este repositorio y lo que el agente no lee |
| Cómo entra un cambio | Del issue a la fusión, paso a paso, con quién hace cada uno |
| Lo que se escribe para los agentes | Cada fichero, qué lleva y quién lo cambia |
| Agentes en la nube | Para qué sí y para qué no |

🔎 **Por qué cada punto dice dónde se configura.** Una política que dice «usamos Auto-review» sin decir dónde se elige se queda en una intención. Con «Settings › Agents › Approvals & Execution» al lado, cualquiera lo comprueba en un minuto.

Cuando estén los cuatro, pídele al agente que los ordene:

```
Junta en docs/politica-equipo.md estos cuatro apartados: [pega los cuatro apartados]. No añadas nada que no esté aquí. En cada punto, di dónde se configura o en qué fichero está escrito, sacándolo del repositorio. Enséñamela antes de guardarla.
```

---

## Ejercicio 2 · Los agentes en la nube

> 📘 **Concepto: agentes en la nube.** Los Cloud Agents trabajan en máquinas virtuales en la nube, guardan una copia cifrada del código y salen a internet por defecto. Piden un plan que los incluya, y entregan su trabajo como un pull request más.

Decide con tu grupo, en dos o tres líneas, para qué issues sí y para cuáles no. Piensa en los datos que necesita cada issue y en a qué red tiene que llegar.

---

## Ejercicio 3 · Llévala por el mismo camino que el código

```powershell
git switch -c feature/politica-equipo
git add docs/politica-equipo.md
git commit -m "docs: la política del equipo para trabajar con agentes"
git push -u origin feature/politica-equipo
```

Abre el pull request con la plantilla. Lo revisa y lo aprueba otra persona del grupo, y lo fusionas tú.

---

## Ejercicio 4 · Qué te llevas a tu equipo

Contesta en una frase en el chat de la clase:

1. ¿Qué escribirías primero en tu proyecto: el `AGENTS.md`, una skill o un agente?
2. ¿Qué norma de las que se miran siempre en tus revisiones va a ir en él?
3. ¿Quién de tu equipo la revisaría?

---

## ✅ Cuándo está terminado

- [ ] La política tiene los cuatro apartados.
- [ ] Cada punto dice dónde se configura o en qué fichero está escrito.
- [ ] Recoge lo que salió en los laboratorios 1 y 10.
- [ ] Ha entrado en `main` con un pull request revisado por otra persona.

## Compara con la referencia

Rama `paso-8-final`: `docs/politica-equipo.md`. La tuya no tiene que parecerse: es la de tu equipo.

## Y ahora

Lo que se ha construido en estas seis sesiones se repite en cualquier proyecto: unas normas en `AGENTS.md`, una skill por cada cosa que tu equipo hace siempre igual, un equipo de agentes que planifica, programa y verifica, y una persona que lee la diferencia antes de fusionar. ¿Cuál es la primera skill que va a tener tu proyecto?
