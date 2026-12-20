---
name: frontend-react
description: Crea o cambia la pantalla de pedidos, en React con Vite y TypeScript, dentro de frontend/. Úsalo para añadir un botón o un dato a la ficha del pedido, una llamada nueva a la API o un tipo que refleja un DTO del backend.
---

# Skill: la pantalla en React

## Cuándo usar este skill

- Una funcionalidad nueva de la API tiene que verse en la pantalla: un botón, un campo, un estado.
- Un DTO del backend ha cambiado y el tipo de TypeScript tiene que seguirle.
- Hay que tocar el proxy de Vite hacia la API.

## Antes de empezar

Lee siempre:

1. `docs/analisis-diseno.md`, secciones 4 (modelo) y 5 (endpoints).
2. `Dtos/PedidosDtos.cs`: los DTO son la fuente de verdad de los tipos de TypeScript.
3. Lo que ya hay en `frontend/src/`, para seguir su estilo en vez de inventar otro.

Si el endpoint que necesitas no existe en la API, para: primero va la cadena de `nueva-feature`.

## Cómo está organizada

```
frontend/
├── vite.config.ts              ← proxy de /api hacia https://localhost:5001
└── src/
    ├── main.tsx
    ├── App.tsx                 ← la lista de pedidos, con el filtro por estado
    ├── formato.ts              ← fechas en hora local e importes en euros
    ├── types/index.ts          ← los tipos, espejo de los DTO
    ├── services/
    │   ├── api.ts              ← fetchApi: la única función que llama a fetch
    │   └── pedidosService.ts   ← una función por endpoint
    └── components/
        └── DetallePedido.tsx   ← la ficha del pedido, con sus acciones
```

Las reglas de diseño:

- Una función de servicio por endpoint, exportada con nombre, que pasa por `fetchApi`. Ningún componente llama a `fetch`.
- Los componentes reciben los datos por props y avisan de los cambios con una función (`onCambio`).
- Los nombres van en castellano, como en el backend: `cancelarPedido`, `DetallePedido`, `formatearImporte`.
- Los textos de la pantalla, en español.

## Procedimiento

### Paso 1 — Tipos

Añade o cambia el tipo en `src/types/index.ts`. Equivalencias:

| C# | TypeScript |
|---|---|
| `int`, `decimal` | `number` |
| `string` | `string` |
| `bool` | `boolean` |
| `DateTime` | `string` (ISO 8601, en UTC) |
| `int?`, `decimal?` | `number \| null` |
| `string?`, `DateTime?` | `string \| null` |
| enum `EstadoPedido` | la lista `ESTADOS` y su tipo derivado |

Un valor nuevo de un enum se añade a la lista `ESTADOS` y, si tiene color propio, a `App.css` como `.estado-<valor en minúsculas>`.

### Paso 2 — Servicio

Una función en `src/services/pedidosService.ts`, con el mismo patrón que las demás:

```typescript
export const cancelarPedido = (id: number, motivo: string) =>
  fetchApi<Pedido>(`${BASE}/${id}/cancelar`, { method: 'POST', body: JSON.stringify({ motivo }) })
```

### Paso 3 — Componente

- Las acciones de un pedido van en `DetallePedido.tsx`, dentro de `<div className="acciones">`, y solo se ven en los estados que las admiten: los mismos que comprueba la lógica de negocio.
- Cada acción pasa por `ejecutar(...)`, que limpia el error, llama al servicio y devuelve el pedido actualizado a la lista.
- Un dato nuevo del pedido se enseña en la ficha. Las fechas, siempre con `formatearFecha`, y los importes, con `formatearImporte`.

### Paso 4 — Errores

La API responde los errores de reglas de negocio con un 409 y un `ProblemDetails`. La frase para la persona que usa la pantalla está en el campo `detail`, y eso es lo que se enseña: nunca el JSON entero.

### Paso 5 — Comprobar

```bash
cd frontend
npm test
npm run build
```

`npm test` pasa las pruebas de `src/**/*.test.ts` con el ejecutor de pruebas de Node, y `npm run build` compila y comprueba los tipos. Una función con lógica propia, como `mensajeDeError`, lleva su prueba. `npm run dev` lo arranca una persona: no lo lances.

## El proxy de Vite

La API va por HTTPS con el certificado de desarrollo de .NET, así que el proxy apunta a `https://localhost:5001` con `secure: false`. Si apuntara a HTTP, la API respondería con una redirección 307 y la petición perdería sus cabeceras por el camino.
