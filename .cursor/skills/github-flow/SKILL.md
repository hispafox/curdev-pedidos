---
name: github-flow
description: Lleva un cambio del issue al pull request en GitHub con la CLI gh. Úsalo para leer un issue, crear su rama, abrir el pull request que lo cierra o comentar en el issue.
---

# Skill: del issue al pull request

## Cuándo usar este skill

- Te dan un número de issue: «arregla el #3», «haz el issue 7».
- El orquestador ha terminado y hay que abrir el pull request.
- Hay que dejar un comentario en un issue.

## Antes de nada: el repositorio

```bash
git remote -v
gh auth status
```

El owner y el repositorio salen de `git remote -v`, nunca de memoria. Si `gh` no tiene sesión, para y dilo: la sesión la inicia una persona.

## 1. Leer el issue

```bash
gh issue view <número>
```

Del issue sacas qué pasa, cómo reproducirlo y qué se espera. Si es una incidencia de `docs/incidencias.md`, lee también su entrada.

## 2. Crear la rama

Desde `main` al día:

```bash
git switch main
git pull
git switch -c feature/<número>-<slug>
```

El slug, en minúsculas y con guiones: `feature/3-errores-legibles`.

## 3. Hacer el cambio

- Una corrección pequeña: la skill de la capa que toca y `pruebas`, con una prueba que falle antes del arreglo y pase después.
- Una funcionalidad: el orquestador, que ya trabaja en su rama.

El mensaje del commit, con `commit-message`, y en el pie `Refs #<número>`.

## 4. Abrir el pull request

```bash
git push -u origin feature/<número>-<slug>
gh pr create --base main --title "<resumen>" --body-file <fichero con la plantilla rellena>
```

- El cuerpo sigue `.github/PULL_REQUEST_TEMPLATE.md` y empieza por `Closes #<número>`: al fusionar, GitHub cierra el issue.
- El push y el pull request se hacen solo cuando la persona lo ha pedido.

## 5. Comentar en el issue

```bash
gh issue comment <número> --body "Pull request abierto: #<número del PR>"
```

## Lo que este skill no hace

- No fusiona: el pull request lo revisa y lo fusiona una persona.
- No hace `git push --force` ni trabaja sobre `main`.
