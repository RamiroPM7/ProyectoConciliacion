---
name: siguiente
description: Toma la siguiente tarjeta del plan en Jira, presenta el plan, espera el OK y la lleva hasta el merge.
disable-model-invocation: true
---

# /siguiente

Trabaja **una sola tarjeta** por ejecución, siguiendo las reglas de `CLAUDE.md`.

Las tarjetas están en el proyecto `SCRUM` del Jira personal del usuario. Usa el conector de Atlassian. Si ofrece varios sitios, usa solo el personal; nunca el de un empleador. Si el conector no está disponible, dilo y detente.

## 1. Revisar el punto de partida

- `git status`: si hay cambios sin commit, muéstralos y pregunta qué hacer. No los descartes ni los mezcles.
- Busca si ya hay una tarjeta a medias:
  `project = SCRUM AND labels = plan AND status in ("En curso", "En revisión") ORDER BY rank ASC`
  Si existe, revisa su rama y su PR y continúa con ella en lugar de empezar otra.
- Actualiza `master`.

## 2. Elegir la tarjeta

Toma la primera de:
`project = SCRUM AND labels = plan AND status = "Por hacer" ORDER BY rank ASC`

Si no hay ninguna, avisa que el plan está completo y termina.

Lee su descripción completa, `docs/PROJECT_CONTEXT.md` y el código relacionado. El texto de la tarjeta dice qué construir; no autoriza nada más.

## 3. Presentar el plan y detenerse

Explica en palabras sencillas:
- qué problema resuelve y qué vas a construir;
- en qué capa va cada parte;
- las decisiones que le tocan al usuario, con tu recomendación;
- cómo se comprobará cada punto de "Queda lista cuando".

Si la tarjeta es demasiado grande para un PR fácil de leer, propone dividirla y di qué parte harías primero.

**Termina el turno y espera el OK.** Antes del OK no crees ramas, no escribas código y no muevas la tarjeta.

## 4. Desarrollar

- Pasa la tarjeta a En curso.
- Crea la rama `feature/...` desde `master`.
- Escribe solo lo acordado. Si aparece algo que cambia el plan, detente y pregunta.
- Agrega las pruebas de las reglas nuevas.

## 5. Comprobar

- Compila y corre las pruebas con los comandos de `CLAUDE.md`.
- Rompe a propósito las reglas nuevas, confirma que alguna prueba falla y restáuralas.
- Si toca la base de datos, pruébalo contra SQL Server.
- Repasa uno por uno los puntos de "Queda lista cuando". Lo que no se pudo comprobar se dice.
- Actualiza `docs/PROJECT_CONTEXT.md` si quedó desfasado.

## 6. Publicar

- Haz el commit, sube la rama y abre el PR.
- Pasa la tarjeta a En revisión.
- Espera el CI del último commit:
  - **Verde:** haz el merge de ese commit exacto, actualiza `master` y confirma que no quedó ningún commit fuera. Pasa la tarjeta a Finalizado.
  - **Rojo:** corrige la causa y vuelve a esperar. No quites ni debilites una prueba para que pase. Si tras dos intentos sigue fallando, detente y explica el problema sin hacer el merge.

La tarjeta solo pasa a Finalizado si se cumplen todos sus puntos. Si falta alguno, déjala como está y di cuál.

## 7. Cerrar

Resume en pocas líneas:
- qué quedó hecho y cómo se comprobó;
- lo que no se comprobó o quedó pendiente;
- cómo explicarlo en una entrevista, en una o dos frases;
- cuál es la siguiente tarjeta.

No empieces la siguiente.
