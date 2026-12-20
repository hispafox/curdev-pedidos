# 🧪 Laboratorio 4 · Confirmar un pedido, revisado antes de guardarlo

Confirmar un pedido es la funcionalidad con más reglas: comprueba el estado, calcula el total con el cálculo heredado, emite la factura y apunta la fecha. Aquí la construye el agente con un plan delante, y tú revisas el cambio fichero a fichero, vuelves atrás con un checkpoint y escribes el commit con su skill.

> ⏱️ 35 min · **Sesión 2** · **Necesitas:** Grok Build y el SDK de .NET 10 · **Parte de:** tu carpeta del laboratorio 3

## Conceptos que aparecen

| 📘 Concepto | Dónde |
|---|---|
| Revisar la diferencia | Ejercicio 2 |
| Checkpoint | Ejercicio 2 |
| El terminal y las pruebas | Ejercicio 3 |
| Mensaje de commit | Ejercicio 3 |

## Punto de partida

En tu carpeta tienes el proyecto con la lista y la ficha de pedidos, y sus pruebas en verde.

**Al acabar tendrás:**

| Sale | Qué es |
|---|---|
| F-04 y F-08 | Confirmar un pedido, con su factura, y ver las facturas de un pedido |
| Un commit con su mensaje | Escrito con la skill `commit-message` |

---

## Ejercicio 1 · El plan

### Tarea 1.1 · Pídelo

En modo **Plan**, en una conversación nueva:

```
/nueva-feature F-04 Confirmar y F-08 Facturas del pedido. El total sale de Tarifas/CalculadoraTarifas.cs, sin cambiarlo.
```

### Tarea 1.2 · Léelo con el documento funcional al lado

Abre `docs/app/pedidos.md` por la sección «Reglas de negocio» y busca cada regla en el plan:

| Qué buscas | Dónde debería estar |
|---|---|
| Solo se confirma un pedido pendiente | En la lógica, con `ReglaNegocioException` |
| La fecha de confirmación y la de la factura | Pedidas al `TimeProvider` |
| El total | Calculado por la clase heredada, sin tocarla |
| Las pruebas | Una de la lógica por regla, y una de integración por respuesta |

Si falta algo, pídeselo antes de aceptar. Cuando te convenza, acéptalo.

---

## Ejercicio 2 · Revisa lo que ha hecho

> 📘 **Concepto: revisar la diferencia.** Leer, fichero a fichero, lo que ha cambiado. El agente te enseña un resumen; la diferencia te enseña lo que ha hecho de verdad. Nada se guarda sin haberla leído.

### Tarea 2.1 · Lee el cambio entero

Abre Source Control y recorre los ficheros uno por uno. Fíjate sobre todo en tres:

| Fichero | Qué miras |
|---|---|
| `Tarifas/CalculadoraTarifas.cs` | Que no aparezca en la lista. Si aparece, lo ha tocado |
| La lógica del pedido | Dónde comprueba el estado y qué lanza si no es pendiente |
| Las pruebas | Que la fecha de la factura se compruebe con un reloj fijo |

### Tarea 2.2 · Vuelve atrás con un checkpoint

> 📘 **Concepto: checkpoint.** Cada mensaje que le mandas al agente deja una marca. **Restore Checkpoint**, junto a ese mensaje, devuelve los ficheros a como estaban antes de él. Los mensajes de la conversación se quedan. Funciona aparte de Git, así que sirve también para lo que todavía no has guardado.

En la misma conversación, pide un cambio que no quieres:

```
Pon el mensaje de error de confirmar un pedido que no está pendiente en inglés.
```

Mira la diferencia. Ahora pulsa **Restore Checkpoint** en ese mensaje.

→ **Qué esperar:** el mensaje vuelve a estar en español. Lo que hizo el agente antes, la confirmación entera, sigue ahí.

🔎 **Por qué probarlo ahora.** Cuando lo necesites de verdad, el agente habrá cambiado diez ficheros en un sitio que no esperabas. Es mejor que el botón ya lo conozcas.

---

## Ejercicio 3 · Las pruebas y el commit

### Tarea 3.1 · Pasa las pruebas tú

Abre el terminal del editor desde el menú Terminal:

```powershell
dotnet test
```

→ **Qué esperar:** todas en verde, las que ya había y las nuevas. Si alguna falla, pégale al agente el fallo y pídele que lo arregle sin tocar la prueba.

### Tarea 3.2 · El mensaje de commit

```
/commit-message
```

→ **Qué esperar:** un mensaje con un tipo y un ámbito en la primera línea, por ejemplo `feat(PedidoLogica): …`, y debajo qué cambia y por qué. Léelo; si dice algo que no está en el cambio, corrígelo.

### Tarea 3.3 · Guárdalo

Haz el commit con ese mensaje desde Source Control o desde el terminal.

---

## ✅ Cuándo está terminado

- [ ] El plan tenía las cuatro cosas del ejercicio 1, antes de aceptarlo.
- [ ] `Tarifas/CalculadoraTarifas.cs` no ha cambiado.
- [ ] Has usado **Restore Checkpoint** al menos una vez.
- [ ] `dotnet test` en verde, lanzado por ti.
- [ ] El commit lleva el mensaje de la skill, revisado.

## Compara con la referencia

Rama `paso-3-skills`: la confirmación está en la lógica del pedido y en la de facturación, con sus pruebas en `Tests/LogicaNegocio/`.

## Para seguir

Faltan F-03 Crear, F-05 Enviar, F-06 Entregar y F-07 Devolver. Constrúyelos con `/nueva-feature`, uno por conversación, o trae la referencia para empezar el laboratorio 5 con el proyecto completo:

```powershell
git fetch https://github.com/hispafox/curdev-pedidos.git paso-3-skills
git checkout FETCH_HEAD -- .
git commit -m "Traigo el paso 3 de la referencia"
```

→ **Qué esperar:** 25 pruebas en verde con `dotnet test`.

## Reto

Abre la Agents Window desde el menú del editor con «Open Agents Window». Lanza ahí, en modo Ask, una pregunta sobre el proyecto mientras en el editor sigues revisando. ¿Qué te llevarías a esa ventana de tu trabajo de cada día?

## Lo que has practicado

Pedir con plan, revisar antes de guardar y volver atrás cuando algo no te convence. **En el laboratorio 5** el que planifica, el que programa y el que revisa dejan de ser la misma conversación: son tres agentes, y un cuarto los coordina.
