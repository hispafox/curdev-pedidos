# 🧪 Laboratorio 11 · Proyecto final: de un issue a un pull request

Todo lo del curso, en un solo cambio y en GitHub. Subes tu carpeta a un repositorio tuyo, le pones integración continua, abres un issue con la última incidencia y el agente lo lleva hasta el pull request. Lo revisan la integración continua, Bugbot y un compañero, y lo fusiona una persona.

> ⏱️ 140 min, y 30 de revisión en parejas · **Sesión 6** · **Necesitas:** Grok Build, el SDK de .NET 10, Node.js LTS, una cuenta de GitHub y la CLI de GitHub · **Parte de:** tu carpeta del laboratorio 10

## Conceptos que aparecen

| 📘 Concepto | Dónde |
|---|---|
| Integración continua | Ejercicio 1 |
| Issue | Ejercicio 2 |
| Pull request | Ejercicio 3 |
| La revisión en parejas | Ejercicio 4 |

## Punto de partida

Tu carpeta tiene la aplicación entera, con INC-1 e INC-2 resueltas, la plantilla de pull request, las reglas de Bugbot y `.cursorignore`. Queda abierta INC-3: los mensajes de error se ven en JSON.

**Al acabar tendrás:**

| Sale | Qué es |
|---|---|
| Tu repositorio en GitHub | Con `main` y la integración continua en verde |
| `.cursor/skills/github-flow/` | La skill que lleva un cambio del issue al pull request |
| Un issue y su pull request | INC-3, resuelta, revisada y fusionada |

---

## Ejercicio 1 · Tu repositorio, con integración continua

### Tarea 1.1 · Súbelo

En GitHub, crea un repositorio vacío, sin README ni licencia. En tu carpeta, con la dirección que te da GitHub:

```powershell
git remote add origin https://github.com/<tu-usuario>/mi-pedidos.git
git push -u origin main
```

Inicia sesión en la CLI de GitHub, una vez:

```powershell
gh auth login
```

### Tarea 1.2 · La integración continua

> 📘 **Concepto: integración continua.** Cada vez que alguien sube un cambio a `main` o abre un pull request, GitHub compila y pasa las pruebas en una máquina limpia. Si algo falla ahí, falla para todos igual, y no depende de lo que tenga instalado cada uno.

En modo **Agent**:

```
Escribe .github/workflows/ci.yml para GitHub Actions. Se lanza con cada push a main y cada pull request a main, con permiso solo de lectura. Dos trabajos: la API, que instala .NET con la versión de global.json, restaura, compila en Release y pasa las pruebas; y la pantalla, en frontend/, que instala Node 22, hace npm ci y npm run build.
```

Súbelo:

```powershell
git add .github/workflows/ci.yml
git commit -m "ci: compilar y probar la API y la pantalla"
git push
```

→ **Qué esperar:** en la pestaña **Actions** de tu repositorio, los dos trabajos en verde.

### Tarea 1.3 · Trae la skill de GitHub

```powershell
git fetch https://github.com/hispafox/curdev-pedidos.git paso-8-final
git checkout FETCH_HEAD -- .cursor/skills/github-flow
git commit -m "La skill github-flow"
git push
```

Ábrela y fíjate en dos cosas: saca el repositorio de `git remote -v`, y no fusiona nunca.

---

## Ejercicio 2 · El issue

> 📘 **Concepto: issue.** La tarea, escrita en GitHub, con su número. El cambio que la resuelve dice ese número en su rama, en su commit y en su pull request, así que cualquiera puede seguir el rastro de por qué se cambió algo.

En tu repositorio, pestaña **Issues**, crea uno:

- **Título:** `INC-3 · Los mensajes de error se ven en JSON`
- **Descripción:** copia la entrada de INC-3 de `docs/incidencias.md`.

Apunta su número.

---

## Ejercicio 3 · Del issue al pull request

> 📘 **Concepto: pull request.** La petición de llevar una rama a `main`. Junta la diferencia, la conversación sobre ella y las comprobaciones. Con `Closes #` y el número del issue en su descripción, al fusionarlo GitHub cierra el issue.

### Tarea 3.1 · Que lo lleve el agente

En modo **Agent**, en una conversación nueva, con el número de tu issue:

```
/github-flow Arregla el issue #<número>. La pantalla tiene que enseñar el campo detail de la respuesta cuando la API devuelve un error, y si no viene, una frase que se entienda. Escribe antes una prueba que falle, con el ejecutor de pruebas de Node y sin dependencias nuevas, y añade npm test a la integración continua. No abras el pull request hasta que te lo diga.
```

→ **Qué esperar:** una rama `feature/<número>-<slug>`, una prueba que falla y después pasa, `npm test` y `npm run build` en verde, y un commit con `Refs #<número>` en el pie.

### Tarea 3.2 · Revísalo tú antes de subirlo

Recorre la diferencia en Source Control. Comprueba que el cambio está en el único sitio que llama a la API, como dice la skill del frontend.

### Tarea 3.3 · Abre el pull request

```
Abre el pull request con la plantilla.
```

→ **Qué esperar:** un pull request que empieza por `Closes #<número>`, con la plantilla rellena, y un comentario en el issue que lo enlaza.

---

## Ejercicio 4 · La revisión

### Tarea 4.1 · Lo que miran las máquinas

En el pull request, espera a la integración continua: los dos trabajos, ahora con `npm test`. Si en tu cuenta está activo Bugbot, deja sus comentarios según las reglas de `.cursor/BUGBOT.md`. Para pedirle otra pasada, escribe un comentario con `bugbot run`.

Contesta cada comentario de Bugbot: arréglalo, o explica por qué no.

### Tarea 4.2 · La revisión en parejas

> 📘 **Concepto: la revisión en parejas.** Otra persona lee tu diferencia entera con la plantilla delante, y tú la suya. No es un examen: es la última comprobación antes de que el cambio llegue a todos.

Pásale a un compañero la dirección de tu pull request. Con la plantilla delante:

1. Lee la diferencia entera, fichero a fichero.
2. Marca cada casilla que puedas comprobar tú.
3. Deja al menos un comentario: una duda, algo que cambiarías o algo que te llevas.

Cuando tu compañero esté conforme, fusiona tu pull request.

→ **Qué esperar:** el pull request fusionado, el issue cerrado solo y la integración continua de `main` en verde.

---

## ✅ Cuándo está terminado

- [ ] Tu repositorio tiene `main` con la integración continua en verde.
- [ ] El issue tiene su número en la rama, en el commit y en el pull request.
- [ ] La prueba de la pantalla falló antes del arreglo y pasa después.
- [ ] La integración continua lanza `npm test`.
- [ ] Un compañero ha leído tu diferencia entera y ha dejado un comentario.
- [ ] El issue se ha cerrado al fusionar.

## Compara con la referencia

Rama `paso-8-final`: `.github/workflows/ci.yml`, y el último commit, el arreglo de INC-3, con sus 4 pruebas de la pantalla.

## Lo que has practicado

Llevar un cambio de la tarea a `main` con todas las comprobaciones del equipo. **En el laboratorio 12** escribes con tu grupo la política que lo hace repetible en tu equipo.
