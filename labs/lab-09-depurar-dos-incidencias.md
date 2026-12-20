# 🧪 Laboratorio 9 · Dos incidencias, depuradas hasta la prueba

Atención al cliente ha dejado escritas dos incidencias que tocan al dinero: un pedido de 50 € justos paga envío, y un pedido con código de descuento no se puede confirmar. En las dos el orden es el mismo: reproducirla, encontrar la causa, escribir la prueba que falla por ella y, solo entonces, arreglarla. Cada arreglo va en su commit, con la regla que lo justifica.

> ⏱️ 45 min · **Sesión 5** · **Necesitas:** Grok Build y el SDK de .NET 10 · **Parte de:** tu carpeta del laboratorio 8

## Conceptos que aparecen

| 📘 Concepto | Dónde |
|---|---|
| Modo Debug | Ejercicio 1 |
| La prueba que reproduce el error | Ejercicio 1 |
| Cambiar una prueba de caracterización, a propósito | Ejercicio 1 |
| Código heredado | Ejercicio 2 |

## Punto de partida

Tu carpeta tiene el cálculo reordenado y sus pruebas de caracterización, en verde. Una de ellas fija que con 50 € justos se cobra el envío.

**Al acabar tendrás:**

| Sale | Qué es |
|---|---|
| INC-2 resuelta | Con 50 € justos, el envío es gratis |
| INC-1 resuelta | Un código en minúsculas se aplica al confirmar |
| Dos commits `fix` | Uno por incidencia, cada uno con su prueba y su regla |

---

## Ejercicio 1 · INC-2, el envío de los 50 € justos

> 📘 **Concepto: modo Debug.** El modo para los errores que hay que ver pasar para entenderlos. Antes de proponer un arreglo, el agente busca pruebas de lo que ocurre al ejecutar. Se elige con Shift+Tab o en el selector del panel.

### Tarea 1.1 · Encuentra la causa

En modo **Debug**, en una conversación nueva:

```
Investiga INC-2 de @docs/incidencias.md. Dime la causa, con el fichero y la línea, y qué dice RN-14 de @docs/app/pedidos.md. Todavía no cambies nada.
```

→ **Qué esperar:** la comparación del umbral de envío gratis no incluye los 50 € justos. RN-14 dice «a partir de 50 €».

### Tarea 1.2 · Primero la prueba

> 📘 **Concepto: la prueba que reproduce el error.** Antes del arreglo, una prueba que falla por la misma razón que la incidencia. Cuando el arreglo la pone en verde, sabes que has arreglado eso y no otra cosa, y si alguien lo vuelve a romper, la prueba lo dirá.

Aquí la prueba ya existe: es la de caracterización que fija el comportamiento de hoy.

> 📘 **Concepto: cambiar una prueba de caracterización, a propósito.** La caracterización fijó un resultado que no cumplía la regla. Ahora que se arregla, esa prueba cambia: su nombre y su valor esperado pasan a decir lo que pide RN-14. Es el único caso en que una prueba se cambia, y se hace en el mismo commit que el arreglo.

En modo **Agent**:

```
Cambia la prueba de caracterización de los 50 € justos para que espere lo que dice RN-14: envío gratis, 60,50 €. Lánzala y enséñame que falla. Todavía no toques el cálculo.
```

→ **Qué esperar:** una prueba en rojo, que espera 60,50 € y recibe 66,49 €.

### Tarea 1.3 · Ahora el arreglo

```
Arregla el cálculo para que pase esa prueba, con el cambio más pequeño posible. Después, dotnet test. Marca INC-2 como resuelta en docs/incidencias.md.
```

→ **Qué esperar:** un cambio de una línea en la comparación, y todas las pruebas en verde.

### Tarea 1.4 · Guárdalo

```
/commit-message
```

→ **Qué esperar:** un mensaje de tipo `fix` que nombra INC-2 y RN-14.

---

## Ejercicio 2 · INC-1, el código de descuento en minúsculas

> 📘 **Concepto: código heredado.** El que alguien escribió con otras normas y que ya está en uso. Antes de cambiarlo hay que entender lo que hace, y para eso el agente es buen compañero: lee rápido, sigue llamadas y te cuenta el recorrido de un dato.

### Tarea 2.1 · Reprodúcela

Arranca la API tú:

```powershell
dotnet run --launch-profile https
```

En `Pedidos.http`, lanza «Confirmar el pedido 4, que lleva el código "verano10"».

→ **Qué esperar:** un 500, y en el terminal de la API, la traza de la excepción. Para la API con Ctrl+C.

### Tarea 2.2 · Encuentra la causa

En modo **Debug**:

```
Investiga INC-1 de @docs/incidencias.md. Te pego la traza de la API: [pega aquí la traza]. Dime la causa con el fichero y la línea, y qué dice RN-13. Todavía no cambies nada.
```

→ **Qué esperar:** el código se busca tal como lo escribió el cliente, y en los datos está en mayúsculas. RN-13 dice que `verano10` y `VERANO10` son el mismo código.

### Tarea 2.3 · La prueba, y después el arreglo

En modo **Agent**:

```
Escribe una prueba de la lógica que confirme un pedido con el código en minúsculas y espere su descuento. Enséñame que falla. Después arregla la lógica con el cambio más pequeño, lanza dotnet test y marca INC-1 como resuelta.
```

→ **Qué esperar:** la prueba nueva primero en rojo y después en verde, y todas las demás en verde.

### Tarea 2.4 · Guárdalo

```
/commit-message
```

---

## ✅ Cuándo está terminado

- [ ] Cada arreglo tuvo antes su prueba en rojo.
- [ ] La prueba de los 50 € ha cambiado de nombre y de valor, en el mismo commit que el arreglo.
- [ ] Hay una prueba nueva para el código en minúsculas.
- [ ] `dotnet test` en verde.
- [ ] Dos commits `fix`, uno por incidencia.
- [ ] INC-1 e INC-2 dicen «Resuelta» en `docs/incidencias.md`.

## Compara con la referencia

Rama `paso-7-tarifas`, sus dos últimos commits: 48 pruebas. Compara tu arreglo de INC-1 con el suyo: ¿has arreglado la búsqueda o el dato?

## Reto

INC-3 sigue abierta. Lánzala en modo Debug, solo para encontrar la causa, y apunta qué fichero de la pantalla tocarías. La arreglas en el laboratorio 11.

## Lo que has practicado

Depurar con el agente sin saltarte la prueba. **En el laboratorio 10** te pones en el lado del que revisa: qué se le pide a un pull request, qué no tiene que ver el agente y qué revisa una máquina antes que una persona.
