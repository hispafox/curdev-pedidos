# 🧪 Laboratorio 8 · El cálculo de tarifas, con red

`Tarifas/CalculadoraTarifas.cs` lleva años calculando las facturas. Tiene nombres de una letra, condiciones anidadas y los importes escritos dentro del método, y no tiene ni una prueba. Aquí primero escribes las pruebas que fijan lo que hace hoy, también lo que hace mal, y después lo reordenas en pasos pequeños, con las pruebas en verde después de cada uno.

> ⏱️ 55 min · **Sesión 4** · **Necesitas:** Grok Build y el SDK de .NET 10 · **Parte de:** la referencia del paso 6

## Conceptos que aparecen

| 📘 Concepto | Dónde |
|---|---|
| Prueba de caracterización | Ejercicio 1 |
| Refactorizar con red | Ejercicio 2 |
| Pasos pequeños | Ejercicio 2 |

## Punto de partida

Desde aquí trabajas sobre el mismo código que el resto de la clase, para que el cálculo heredado y las incidencias se comporten igual en todas las carpetas. En tu carpeta, sin nada pendiente:

```powershell
git fetch https://github.com/hispafox/curdev-pedidos.git paso-6-pantallas
git checkout FETCH_HEAD -- .
git commit -m "Traigo el paso 6 de la referencia"
```

→ **Qué esperar:** `dotnet test` con 34 pruebas en verde. Tu pantalla queda sustituida por la de la referencia. Si te salen más, son ficheros tuyos con nombres que la referencia no tiene; puedes dejarlos.

**Al acabar tendrás:**

| Sale | Qué es |
|---|---|
| `Tests/Tarifas/CalculadoraTarifasTests.cs` | Las pruebas que fijan el cálculo, una o más por regla, de RN-11 a RN-16 |
| `Tarifas/CalculadoraTarifas.cs` | El mismo cálculo, con un método por regla |
| Dos commits | Uno con las pruebas y otro con el cambio, por separado |

---

## Ejercicio 1 · Las pruebas, antes de tocar nada

> 📘 **Concepto: prueba de caracterización.** Una prueba que apunta lo que el código hace hoy, sin juzgarlo. Si hace algo mal, la prueba lo fija igual, con un comentario. Su trabajo es avisarte si al reordenar cambias el resultado sin querer.

### Tarea 1.1 · Pídelas

En modo **Agent**, en una conversación nueva:

```
Escribe pruebas de caracterización para Tarifas/CalculadoraTarifas.cs en Tests/Tarifas/CalculadoraTarifasTests.cs. No toques el cálculo.

Una prueba por cada regla de RN-11 a RN-16 de @docs/app/pedidos.md, y los bordes de cada una: 10 y 50 unidades, una empresa con 1.000 € justos, un pedido por debajo de 50 € en cada zona, 50 € justos, y un código que deja el pedido por debajo de 50 €.

El valor esperado de cada prueba es el que da el cálculo hoy, aunque no cumpla la regla. Si alguno no la cumple, déjalo así, con un comentario que lo diga, y avísame.
```

### Tarea 1.2 · Mira lo que te avisa

→ **Qué esperar:** las 34 de antes y las nuevas, todas en verde; en la referencia son 12 nuevas, 46 en total. Y un aviso: con 50 € justos el cálculo cobra el envío, y RN-14 dice que a partir de 50 € es gratis. Es la incidencia INC-2 de `docs/incidencias.md`.

⚠️ **Error común.** Dejar que el agente corrija el cálculo para que cumpla la regla. Hoy no se arregla nada: si cambias el resultado y reordenas a la vez, cuando algo falle no sabrás cuál de las dos cosas ha sido.

### Tarea 1.3 · Guárdalas solas

```
/commit-message
```

→ **Qué esperar:** un mensaje de tipo `test`. Haz el commit solo con el fichero de pruebas.

---

## Ejercicio 2 · Reordénalo en pasos pequeños

> 📘 **Concepto: refactorizar con red.** Cambiar cómo está escrito el código sin cambiar lo que hace. La red son las pruebas del ejercicio 1: si después de un paso siguen en verde, el resultado no ha cambiado.

### Tarea 2.1 · Pide el plan

En modo **Plan**:

```
Refactoriza Tarifas/CalculadoraTarifas.cs en pasos pequeños: un método por regla, de RN-11 a RN-15, con nombres en castellano, los importes en constantes con nombre y el redondeo de RN-16 al final. El método público no cambia de firma. Después de cada paso, dotnet test. No cambies ningún resultado: la prueba de los 50 € justos tiene que seguir esperando lo que espera hoy.
```

Mira que el plan tenga varios pasos y que cada uno acabe con `dotnet test`. Acéptalo.

### Tarea 2.2 · Síguelo paso a paso

> 📘 **Concepto: pasos pequeños.** Un cambio que se puede deshacer entero si una prueba se pone en rojo. Si cada paso es pequeño, el que falla es el último, y el checkpoint de ese mensaje te devuelve al anterior.

Si en algún paso una prueba se pone en rojo, no le pidas que la arregle: pulsa **Restore Checkpoint** en ese mensaje y pídele el paso más pequeño.

→ **Qué esperar:** al final, un método por regla, las mismas pruebas en verde y la de los 50 € sin tocar.

### Tarea 2.3 · Comprueba que las pruebas no han cambiado

```powershell
git diff --stat
```

→ **Qué esperar:** solo `Tarifas/CalculadoraTarifas.cs`. Si aparece el fichero de pruebas, el agente ha tocado la red: deshazlo.

### Tarea 2.4 · Guárdalo

```
/commit-message
```

→ **Qué esperar:** un mensaje de tipo `refactor`.

---

## ✅ Cuándo está terminado

- [ ] Todas las pruebas en verde, las 34 de antes y las de caracterización.
- [ ] La prueba de los 50 € justos fija lo que hace hoy, con un comentario que nombra la incidencia.
- [ ] El cálculo tiene un método por regla, y su firma pública es la misma.
- [ ] El commit del cambio no toca el fichero de pruebas.
- [ ] Hay dos commits, `test` y `refactor`, por separado.

## Compara con la referencia

Rama `paso-7-tarifas`, sus dos primeros commits: las pruebas y el cálculo reordenado. Compara tus nombres de método con los suyos.

## Reto

Pídele al agente, en modo Ask, qué prueba falta para que una regla quede bien fijada. Escríbela y comprueba que sigue en verde.

## Lo que has practicado

Tocar código heredado sin miedo, porque las pruebas avisan. **En el laboratorio 9** cambias el resultado a propósito: arreglas dos incidencias, cada una con la prueba que la reproduce primero.
