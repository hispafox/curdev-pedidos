# 🧪 Laboratorio 6 · Cancelar un pedido, con el orquestador

Una orden y cuatro agentes. Le pides al orquestador que se puedan cancelar pedidos, y él se encarga del resto: el planificador escribe el plan, el desarrollador lo programa capa a capa, el verificador lo comprueba, y si algo no cumple vuelven a empezar, tres veces como mucho. Al final hay un commit en una rama nueva, y tú lo revisas antes de llevarlo a `main`.

> ⏱️ 45 min · **Sesión 3** · **Necesitas:** Grok Build y el SDK de .NET 10 · **Parte de:** tu carpeta del laboratorio 5

## Conceptos que aparecen

| 📘 Concepto | Dónde |
|---|---|
| Orquestador | Ejercicio 1 |
| Bucle de verificación | Ejercicio 1 |
| Rama de la funcionalidad | Ejercicio 2 |
| `@Branch` | Ejercicio 2 |

## Punto de partida

Tu carpeta tiene las ocho primeras funcionalidades, 25 pruebas en verde y los seis agentes, y estás en `main` sin nada pendiente.

**Al acabar tendrás:**

| Sale | Qué es |
|---|---|
| `docs/plan-cancelar-pedido.md` | El plan, escrito por el planificador |
| F-09 Cancelar | El endpoint, la migración y sus pruebas |
| La rama `feature/cancelar-pedido` | Con el commit del orquestador, ya llevada a `main` |

---

## Ejercicio 1 · Una orden

> 📘 **Concepto: orquestador.** El agente con el que hablas. No escribe código: lanza a los especialistas en orden, les pasa lo que necesitan y hace el commit al final. Es el único que hace commit, y nunca en `main` ni con push.

### Tarea 1.1 · Lánzala

En modo **Agent**, en una conversación nueva:

```
/orquestador F-09 Cancelar: un pedido pendiente o confirmado se puede cancelar con su motivo, como dice RN-07 de docs/app/pedidos.md.
```

### Tarea 1.2 · Sigue el ciclo

> 📘 **Concepto: bucle de verificación.** Si el verificador dice REVISAR, el orquestador le devuelve al desarrollador la lista de lo que falta, y el verificador mira otra vez. Tres vueltas como mucho. Si a la tercera no hay APROBADO, para y te lo cuenta, sin commit.

```mermaid
flowchart LR
    O[Orquestador] --> P[Planificador<br/>escribe el plan]
    P --> D[Desarrollador<br/>aplica las skills]
    D --> V{Verificador}
    V -- REVISAR --> D
    V -- APROBADO --> C[Commit en<br/>feature/cancelar-pedido]
```

Mientras trabaja, anota:

| Qué miras | Qué ves |
|---|---|
| ¿A quién lanza primero? | |
| ¿Cuántas vueltas da el verificador? | |
| Si dijo REVISAR, ¿qué faltaba? | |
| ¿En qué rama acaba el commit? | |

→ **Qué esperar:** un resumen final con la rama, el commit, los ficheros cambiados y las pruebas. Si se queda sin APROBADO, mira la sección 12 de `docs/ARQUITECTURA-AGENTES.md`.

⚠️ **Error común.** Interrumpirlo para corregir. Mientras el ciclo esté en marcha, déjalo. Lo que no te guste lo verás en la revisión del ejercicio 2, y se arregla con otra orden.

---

## Ejercicio 2 · Revisa la rama antes de llevarla a main

> 📘 **Concepto: rama de la funcionalidad.** Cada cambio va en su rama, `feature/` y un nombre corto. `main` solo recibe lo que alguien ha revisado.

### Tarea 2.1 · Comprueba dónde estás

```powershell
git branch
git log --oneline -3
```

→ **Qué esperar:** estás en `feature/cancelar-pedido`, con un commit nuevo encima de `main`.

### Tarea 2.2 · Pregúntale por la rama entera

> 📘 **Concepto: `@Branch`.** Pone delante del agente la diferencia entre tu rama y `main`. Sirve para preguntar por todo el cambio de una vez.

En modo **Ask**:

```
@Branch ¿Qué cambia esta rama respecto a main? Dime si hay algo que el plan docs/plan-cancelar-pedido.md no pedía.
```

### Tarea 2.3 · Comprueba tres cosas tú

| Qué compruebas | Cómo |
|---|---|
| Las pruebas | `dotnet test`: 25 de antes y las nuevas, todas en verde |
| La migración | Un fichero nuevo en `Migrations/`, creado por Entity Framework |
| Que un pedido enviado no se cancela | Busca la prueba que lo comprueba y el 409 que espera |

### Tarea 2.4 · Llévala a main

```powershell
git switch main
git merge feature/cancelar-pedido
```

---

## ✅ Cuándo está terminado

- [ ] Has dado una sola orden y el orquestador ha llegado hasta el commit.
- [ ] Sabes cuántas vueltas dio el verificador.
- [ ] El commit está en `feature/cancelar-pedido`, no en `main`, y no se ha hecho push.
- [ ] `dotnet test` en verde, con las pruebas nuevas de la cancelación.
- [ ] Has revisado la rama antes de llevarla a `main`.

## Compara con la referencia

Rama `paso-5-orquestador`: el plan, la migración `AgregarCancelacion`, `POST /api/pedidos/{id}/cancelar` y 9 pruebas nuevas, 34 en total.

## Reto

Pídele al orquestador otra funcionalidad que no esté en el documento funcional, por ejemplo una nota interna en el pedido. ¿Qué hace el planificador cuando el documento funcional no dice nada?

## Lo que has practicado

Darle una orden a un equipo y revisar lo que entrega. **En el laboratorio 7** el equipo construye la pantalla en React, con una skill nueva para el frontend.
