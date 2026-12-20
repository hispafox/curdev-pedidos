# 🧪 Laboratorio 7 · La pantalla de pedidos

La API ya hace todo lo que pide el documento funcional, pero atención al cliente no trabaja con Scalar. Aquí el agente construye la pantalla en React: la lista con su filtro y la ficha con los botones de lo que se puede hacer con cada pedido. Llega una skill nueva, la del frontend, y al final, las primeras incidencias que ha apuntado atención al cliente.

> ⏱️ 40 min · **Sesión 4** · **Necesitas:** Grok Build, el SDK de .NET 10 y Node.js LTS · **Parte de:** tu carpeta del laboratorio 6

## Conceptos que aparecen

| 📘 Concepto | Dónde |
|---|---|
| Una skill para otra parte del proyecto | Ejercicio 1 |
| Los tipos como espejo de los DTO | Ejercicio 2 |
| Incidencia | Ejercicio 3 |

## Punto de partida

Tu carpeta tiene la API con las nueve funcionalidades y sus pruebas en verde. Añade `npm install` a tu lista de permitidos solo si tu equipo lo acepta; si no, el agente te pedirá permiso la primera vez.

**Al acabar tendrás:**

| Sale | Qué es |
|---|---|
| `.cursor/skills/frontend-react/` | La skill de la pantalla |
| `frontend/` | La pantalla en React con Vite y TypeScript |
| `docs/incidencias.md` | Tres incidencias abiertas |

---

## Ejercicio 1 · La skill del frontend

### Tarea 1.1 · Tráela

```powershell
git fetch https://github.com/hispafox/curdev-pedidos.git paso-6-pantallas
git checkout FETCH_HEAD -- .cursor/skills/frontend-react
git commit -m "La skill del frontend"
```

### Tarea 1.2 · Léela

Abre `.cursor/skills/frontend-react/SKILL.md`:

| Qué buscas | Pregúntate |
|---|---|
| Qué lee antes de empezar | ¿Por qué los DTO de la API? |
| Cómo está organizada la carpeta | ¿Cuántos sitios llaman a `fetch`? |
| Qué hace si falta un endpoint | ¿Lo inventa en la pantalla, o para? |

🔎 **Por qué solo un sitio llama a la API.** Si mañana cambia cómo se tratan los errores, se cambia una función y no veinte componentes. Lo vas a necesitar en el laboratorio 11.

---

## Ejercicio 2 · La pantalla

> 📘 **Concepto: los tipos como espejo de los DTO.** Los tipos de TypeScript de la pantalla copian los DTO de la API, campo a campo. Si la API cambia un DTO, `npm run build` falla hasta que el tipo le sigue, y así el error salta al compilar y no delante del usuario.

### Tarea 2.1 · Pide el plan

En modo **Plan**:

```
/frontend-react Crea la pantalla desde cero en frontend/, con la organización que describe la skill: la lista de pedidos con el filtro por estado y la ficha del pedido con los botones de las operaciones que admite su estado, como dice la sección «Pantallas» de @docs/app/pedidos.md. Devolver y cancelar piden el motivo. Tiene que compilar con npm run build.
```

Comprueba en el plan que los tipos salen de `Dtos/PedidosDtos.cs` y que el proxy de Vite apunta a `https://localhost:5001`. Acéptalo.

→ **Qué esperar:** `npm run build` sin errores dentro de `frontend/`.

### Tarea 2.2 · Mírala funcionando

Arráncala tú, en dos terminales. En la primera, en la carpeta del proyecto:

```powershell
dotnet run --launch-profile https
```

En la segunda. Si el agente no lanzó `npm install` al crear la pantalla, lánzalo antes:

```powershell
cd frontend
npm run dev
```

Abre http://localhost:5173. Filtra por estado, abre un pedido pendiente y cancélalo con un motivo.

→ **Qué esperar:** el pedido pasa a cancelado y en la ficha sale su motivo. Para parar, Ctrl+C en cada terminal.

### Tarea 2.3 · Guárdalo

```
/commit-message
```

Haz el commit con ese mensaje.

---

## Ejercicio 3 · Llegan las incidencias

> 📘 **Concepto: incidencia.** Lo que alguien ve que falla, contado por quien lo ve: qué pasa y cómo reproducirlo. La causa está por averiguar, y eso es trabajo tuyo.

### Tarea 3.1 · Tráelas

Atención al cliente ha probado la pantalla de la referencia y ha apuntado tres:

```powershell
git checkout FETCH_HEAD -- docs/incidencias.md
git commit -m "Las incidencias de atención al cliente"
```

### Tarea 3.2 · Léelas sin arreglar nada

Abre `docs/incidencias.md`. Para cada una, apunta qué regla del documento funcional crees que no se cumple. Las arreglas en los laboratorios 9 y 11, con el código de la referencia.

---

## ✅ Cuándo está terminado

- [ ] La skill del frontend está en `.cursor/skills/`.
- [ ] `npm run build` compila sin errores.
- [ ] Has visto la lista y has cancelado un pedido desde la ficha.
- [ ] `docs/incidencias.md` está en tu carpeta y has leído las tres.

## Compara con la referencia

Rama `paso-6-pantallas`: `frontend/` y `docs/incidencias.md`. Compara tu `services/api.ts` con el suyo.

## Reto

Escribe una regla de proyecto que solo se aplique a la pantalla. En su cabecera, en vez de `alwaysApply: true`, pon `globs: frontend/**` y una `description`. Pide un cambio pequeño en la pantalla y otro en la API. ¿En cuál la ha tenido en cuenta?

## Lo que has practicado

Llevar el mismo método a otra parte del proyecto con una skill nueva. **En el laboratorio 8** tocas lo que nadie quiere tocar: el cálculo de tarifas heredado, sin pruebas. Primero, las pruebas.
