---
name: diseno-analisis
description: Escribe o regenera docs/analisis-diseno.md, el análisis técnico que sale del documento funcional. Úsala cuando haya que hacer el análisis, diseñar el modelo de datos o los endpoints, o poner el análisis al día después de un cambio en docs/app/.
---

# Análisis y diseño

El análisis es la fuente de verdad del código: las demás skills leen de aquí los nombres, los campos y las rutas. Por eso se escribe antes de programar y se pone al día antes de cambiar el código, nunca después.

## Qué se lee

1. `docs/app/pedidos.md`: las funcionalidades (F-xx), las reglas de negocio (RN-xx) y las pantallas.
2. `AGENTS.md` y `.cursor/rules/`: el stack, las capas y las convenciones.
3. `material/LEEME.md`: lo que viene del sistema anterior y los nombres que obliga a mantener.

Si una funcionalidad o una regla no se entiende, o dos se contradicen, para y pregunta. No la completes con una suposición.

## Qué se escribe

`docs/analisis-diseno.md`, con estas secciones y en este orden:

| Sección | Qué lleva |
|---|---|
| 1. Objetivo | Dos o tres frases: qué hace la aplicación y para quién |
| 2. Stack | Tabla tecnología, versión y rol |
| 3. Arquitectura de capas | El recorrido de una petición, qué hace y qué no hace cada carpeta, y cómo se nombra cada clase |
| 4. Modelo de datos | Una tabla por entidad: campo, tipo y notas, con la regla de la que sale cada restricción |
| 5. Endpoints | Verbo, ruta, cuerpo, funcionalidad y respuesta correcta; los códigos de error, una sola vez; y los campos de cada DTO |
| 6. Dónde se cumple cada regla | Cada RN-xx, con la clase y el método que la hace cumplir |
| 7. Decisiones | Cada decisión con su porqué, en una línea |
| 8. Plan de pruebas | Qué se prueba, dónde y cómo |
| 9. Preguntas abiertas | Lo que el documento funcional no decide |

Cada F-xx y cada RN-xx del documento funcional tiene que aparecer en el análisis. Antes de acabar, compruébalo.

## Al acabar

Di la ruta del fichero, qué ha cambiado si ya existía, y las preguntas abiertas nuevas. No se escribe código en esta skill.
