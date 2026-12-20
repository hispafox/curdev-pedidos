# Los laboratorios, sesión a sesión

Doce laboratorios en seis sesiones. En clase se hace lo principal de cada uno, después de la explicación que lo abre. Lo que pone «para después» está pensado para repetirlo con calma en tu carpeta.

| Sesión | Horas | Laboratorios | Al acabar tienes |
|---|---|---|---|
| **1** | 4 | 1 y 2 | Las normas del equipo para el agente y el análisis técnico, escrito con tu primera skill |
| **2** | 3 | 3 y 4 | Las skills de cada capa y tres funcionalidades hechas y revisadas |
| **3** | 3 | 5 y 6 | Un equipo de agentes y una funcionalidad hecha por él con una sola orden |
| **4** | 3 | 7 y 8 | La pantalla y el cálculo heredado con pruebas, reordenado |
| **5** | 3 | 9 y 10 | Dos incidencias arregladas, la lista de revisión y lo que el agente no lee |
| **6** | 4 | 11 y 12 | Un cambio de principio a fin en GitHub y la política del equipo |

```mermaid
flowchart LR
    subgraph S1[Sesión 1 · el contexto]
        L1[1 AGENTS.md<br/>y reglas] --> L2[2 Análisis y<br/>primera skill]
    end
    subgraph S2[Sesión 2 · las skills]
        L3[3 Skills de<br/>cada capa] --> L4[4 Confirmar,<br/>revisado]
    end
    subgraph S3[Sesión 3 · los agentes]
        L5[5 El equipo] --> L6[6 Cancelar con<br/>el orquestador]
    end
    subgraph S4[Sesión 4 · pantalla y legado]
        L7[7 La pantalla] --> L8[8 Tarifas<br/>con red]
    end
    subgraph S5[Sesión 5 · depurar y revisar]
        L9[9 Dos<br/>incidencias] --> L10[10 Revisión<br/>y riesgos]
    end
    subgraph S6[Sesión 6 · el equipo]
        L11[11 De issue a<br/>pull request] --> L12[12 La política]
    end
    L2 --> L3
    L4 --> L5
    L6 --> L7
    L8 --> L9
    L10 --> L11
```

---

## Sesión 1 · El contexto

| Laboratorio | Min | En clase | Para después |
|---|---|---|---|
| [1 · El entorno, AGENTS.md y dos reglas](lab-01-entorno-y-reglas.md) | 50 | Ejercicios 1 a 5 | El ejercicio 6, en grupo si da tiempo, y el reto |
| [2 · El análisis y tu primera skill](lab-02-analisis-y-primera-skill.md) | 50 | Ejercicio 1 y tareas 2.1 y 2.3 | 2.2 y el reto |

**Conceptos de la sesión:** qué es un agente y qué hace en el editor, los modos Agent y Ask, las reglas de proyecto y `AGENTS.md`, la fuente de verdad, qué es una skill y cómo se escribe.

## Sesión 2 · Las skills

| Laboratorio | Min | En clase | Para después |
|---|---|---|---|
| [3 · Las skills de cada capa](lab-03-las-skills-de-cada-capa.md) | 40 | Ejercicios 1 y 2, y la tarea 3.1 | 3.2, 3.3 y el reto |
| [4 · Confirmar un pedido, revisado antes de guardarlo](lab-04-revisar-lo-que-hace.md) | 35 | Ejercicios 1 y 2 | El ejercicio 3 y el reto |

**Conceptos de la sesión:** la cadena de skills y su orden, el modo Plan, revisar la diferencia antes de aceptar, los checkpoints, el mensaje del commit.

## Sesión 3 · Los agentes

| Laboratorio | Min | En clase | Para después |
|---|---|---|---|
| [5 · El equipo de agentes](lab-05-el-equipo-de-agentes.md) | 30 | Ejercicios 1 y 2 | El ejercicio 3 y el reto |
| [6 · Cancelar un pedido, con el orquestador](lab-06-cancelar-con-el-orquestador.md) | 45 | Ejercicio 1 y tareas 2.1 y 2.2 | 2.3, 2.4 y el reto |

**Conceptos de la sesión:** skills frente a agentes, los subagentes y su cabecera, `readonly`, el orquestador y su ciclo con el verificador, el límite de dos niveles.

## Sesión 4 · La pantalla y el código heredado

| Laboratorio | Min | En clase | Para después |
|---|---|---|---|
| [7 · La pantalla de pedidos](lab-07-las-pantallas.md) | 40 | Ejercicio 1 y tareas 2.1 y 3.1 | 2.2, 2.3, 3.2 y el reto |
| [8 · El cálculo de tarifas, con red](lab-08-tarifas-con-red.md) | 55 | Ejercicio 1 y tareas 2.1 y 2.2 | 2.3, 2.4 y el reto |

**Conceptos de la sesión:** una skill para otra parte del proyecto, las reglas con alcance, la prueba de caracterización, refactorizar en pasos pequeños.

## Sesión 5 · Depurar y revisar

| Laboratorio | Min | En clase | Para después |
|---|---|---|---|
| [9 · Dos incidencias, depuradas hasta la prueba](lab-09-depurar-dos-incidencias.md) | 45 | Ejercicio 1 entero y tareas 2.1 y 2.2 | 2.3, 2.4 y el reto |
| [10 · Revisión, privacidad y riesgos](lab-10-revision-privacidad-y-riesgos.md) | 30 | Se ve como demostración | Ejercicios 1 a 4 |

**Conceptos de la sesión:** el modo Debug, la prueba que reproduce el error, la lista de revisión, Agent Review y Bugbot, `.cursorignore`, el modo de privacidad, los modos de ejecución.

## Sesión 6 · El trabajo en equipo

| Laboratorio | Min | En clase | Para después |
|---|---|---|---|
| [11 · Proyecto final: de un issue a un pull request](lab-11-de-issue-a-pull-request.md) | 140 + 30 | Todo, con la revisión en parejas al final | Repetirlo con otro issue |
| [12 · La política del equipo](lab-12-la-politica-del-equipo.md) | 35 | Ejercicios 1, 2 y 4 | El ejercicio 3 |

**Conceptos de la sesión:** la integración continua, el issue y el pull request, la revisión en parejas, los agentes en la nube, la política del equipo.

---

## Ten a mano

- Tu carpeta `mi-pedidos` y la referencia `curdev-pedidos`, las dos abiertas en Grok Build.
- [INSTALACION.md](../INSTALACION.md): qué instalar antes de cada sesión.
- La tabla «Si te quedas atrás» del [README de los laboratorios](README.md), para traer el paso que te falte.
