# 🧪 Laboratorio 10 · Revisión, privacidad y riesgos

El agente ya escribe código que compila y pasa sus pruebas. Lo que queda es decidir qué tiene que mirar quien lo revisa, qué ficheros no debe leer el agente y qué riesgos trae trabajar con él. En clase se ve como demostración; aquí tienes los pasos para hacerlo tú en tu carpeta.

> ⏱️ 30 min, para después de la sesión · **Sesión 5** · **Necesitas:** Grok Build y el SDK de .NET 10 · **Parte de:** tu carpeta del laboratorio 9

## Conceptos que aparecen

| 📘 Concepto | Dónde |
|---|---|
| La lista de revisión | Ejercicio 1 |
| Revisión asistida | Ejercicio 2 |
| `.cursorignore` | Ejercicio 3 |
| Los riesgos propios de un agente | Ejercicio 4 |

## Punto de partida

Tu carpeta tiene las nueve funcionalidades, la pantalla y dos incidencias resueltas, con todas las pruebas en verde.

**Al acabar tendrás:**

| Sale | Qué es |
|---|---|
| `.github/PULL_REQUEST_TEMPLATE.md` | La lista que acompaña a cada pull request |
| `.cursor/BUGBOT.md` | Las reglas de este proyecto para la revisión automática |
| `.cursorignore` | Los ficheros que el agente no lee |

---

## Ejercicio 1 · La lista de revisión

> 📘 **Concepto: la lista de revisión.** Lo que una persona comprueba antes de aceptar un cambio, escrito para que no dependa de su memoria ni de su humor ese día. En GitHub va en una plantilla que aparece al abrir cada pull request.

### Tarea 1.1 · Escríbela con el agente

En modo **Agent**:

```
Escribe .github/PULL_REQUEST_TEMPLATE.md para este proyecto. Lleva: el issue que cierra, qué cambia en una o dos frases, el plan si lo hizo el orquestador, cómo se ha comprobado (dotnet build, dotnet test, npm run build si se toca la pantalla, el veredicto del verificador) y lo que hace falta antes de fusionar. Sácalo de AGENTS.md y de .cursor/rules/definicion-de-terminado.mdc. Enséñamelo antes de guardarlo.
```

### Tarea 1.2 · Compárala con lo que miras tú

Pon al lado la lista del compañero que revisa, la del laboratorio 1. ¿Hay algo que él mire y la plantilla no pida? Añádelo.

---

## Ejercicio 2 · Una revisión que hace una máquina primero

> 📘 **Concepto: revisión asistida.** Un agente lee la diferencia antes que la persona y señala lo que encuentra. En el editor está **Agent Review**, en Source Control. En GitHub, Bugbot revisa cada pull request y sigue las reglas de `.cursor/BUGBOT.md`. Los dos ayudan; la que acepta sigue siendo una persona.

### Tarea 2.1 · Escribe las reglas para Bugbot

```
Escribe .cursor/BUGBOT.md con lo que la revisión automática tiene que mirar en este proyecto: las capas, las fechas pedidas al TimeProvider, los importes en decimal, las pruebas que trae cada cambio, las de caracterización de Tests/Tarifas/ y las migraciones. Cada regla dice qué es un error. Sácalas de AGENTS.md y de .cursor/rules/.
```

### Tarea 2.2 · Siembra un fallo y mira si lo ve

En una rama de prueba:

```powershell
git switch -c prueba/revision
```

Pídele al agente un cambio que rompe una regla:

```
En la confirmación del pedido, apunta en el registro la hora de confirmación con DateTime.Now.
```

No lo guardes. Abre Source Control y lanza **Agent Review** sobre el cambio.

→ **Qué esperar:** que señale el `DateTime.Now`, porque la hora se pide al `TimeProvider`. Si no lo señala, mira si tu `AGENTS.md` y tus reglas lo dicen claro.

### Tarea 2.3 · Tira la rama

```powershell
git restore .
git switch main
git branch -D prueba/revision
```

---

## Ejercicio 3 · Lo que el agente no lee

> 📘 **Concepto: `.cursorignore`.** Un fichero con la sintaxis de `.gitignore`. Lo que pones ahí no lo leen el agente, el autocompletado ni las menciones con `@`. La documentación avisa: el terminal y las herramientas MCP del agente pueden llegar igualmente. Por eso un secreto no se protege con este fichero, sino no teniéndolo en el repositorio.

### Tarea 3.1 · Escríbelo

Crea `.cursorignore` en la raíz con lo que el agente no necesita leer en este proyecto:

| Qué | Por qué |
|---|---|
| `*.db`, `*.db-shm`, `*.db-wal` y `logs/` | Datos y registros de tu ordenador |
| `appsettings.*.local.json`, `.env` y `.env.*` | Donde irían los secretos de desarrollo |
| `bin/`, `obj/`, `node_modules/` y `frontend/dist/` | Lo que se genera al compilar |

Pon arriba un comentario que diga que no es una barrera de seguridad.

### Tarea 3.2 · Comprueba que no lo lee

En modo **Ask**:

```
¿Cuántos pedidos hay ahora en pedidos.db?
```

→ **Qué esperar:** que no puede leer ese fichero. Fíjate en si propone una orden del terminal para consultarlo: es justo el camino que `.cursorignore` no cierra.

### Tarea 3.3 · Guárdalo todo

```
/commit-message
```

Un solo commit con los tres ficheros.

---

## Ejercicio 4 · Los riesgos propios de un agente

En grupo o tú solo. Para cada riesgo, escribe qué haría tu equipo:

| Riesgo | Lo que dice la documentación | Qué haría tu equipo |
|---|---|---|
| Que ejecute una orden que no querías | Auto-review no es una barrera de seguridad | |
| Que lea un secreto | `.cursorignore` no cierra el terminal ni MCP | |
| Que siga instrucciones escritas en un fichero o en una página | Lo que lee lo tiene delante como cualquier otro texto | |
| Que tu código salga de tu empresa | El modo de privacidad tiene excepciones; con una clave de API propia no hay retención cero | |

Lo que escribas aquí vuelve en el laboratorio 12, cuando se escribe la política del equipo.

---

## ✅ Cuándo está terminado

- [ ] La plantilla de pull request recoge la lista del compañero que revisa.
- [ ] `.cursor/BUGBOT.md` dice qué es un error en este proyecto.
- [ ] Has sembrado un fallo y has visto qué hace Agent Review con él.
- [ ] `.cursorignore` lleva su aviso y deja fuera datos, secretos y lo generado.
- [ ] La tabla de riesgos tiene la columna de tu equipo.

## Compara con la referencia

Rama `paso-8-final`: `.github/PULL_REQUEST_TEMPLATE.md`, `.cursor/BUGBOT.md` y `.cursorignore`.

## Lo que has practicado

Decidir qué mira una persona, qué mira una máquina y qué no mira nadie. **En el laboratorio 11** todo eso se pone en marcha en GitHub, con un issue, un pull request y la revisión de un compañero.
