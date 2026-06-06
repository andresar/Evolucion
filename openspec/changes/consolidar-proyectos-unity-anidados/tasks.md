# Tasks: Consolidar proyectos Unity anidados

## Review Workload Forecast

| Field | Value |
|-------|-------|
| Estimated changed lines | 0 (refactor estructural — solo mv/rm) |
| 400-line budget risk | Low |
| Chained PRs recommended | No |
| Suggested split | Single PR |
| Delivery strategy | ask-always |
| Chain strategy | size-exception |

Decision needed before apply: Yes
Chained PRs recommended: No
Chain strategy: size-exception
400-line budget risk: Low

## Fase 0 — Preparación

- [x] 0.1 `cp -a Evolucion Evolucion.BACKUP` — backup completo del proyecto anidado
- [x] 0.2 Verificar que `openspec/`, `.atl/`, `.gitignore` están intactos en raíz
- [x] 0.3 Verificar que `Assets/_Scripts/Core/`, `Managers/` tienen solo .cs sin .meta (huérfanos)

## Fase 1 — Limpieza de raíz

- [x] 1.1 `rm -rf Assets/_Scripts/Core Assets/_Scripts/Managers` — eliminar directorios huérfanos COMPLETOS (evita nesting al hacer mv)
- [x] 1.2 `rm -rf Assets/_Scripts/Systems Assets/_Scripts/UI` — eliminar subdirs vacíos con .meta obsoletos

## Fase 2 — Migración de assets (con .meta preservando GUIDs)

- [x] 2.1 Scripts Core + Managers: `mv Evolucion/Assets/_Scripts/Core Assets/_Scripts/Core && mv Evolucion/Assets/_Scripts/Managers Assets/_Scripts/Managers`
- [x] 2.2 Scripts Systems + UI: `mv Evolucion/Assets/_Scripts/Systems Assets/_Scripts/Systems && mv Evolucion/Assets/_Scripts/UI Assets/_Scripts/UI`
- [x] 2.3 Escenas: `mkdir -p Assets/_Scenes && mv Evolucion/Assets/Scenes/_Scenes/Main.unity* Assets/_Scenes/ && mv Evolucion/Assets/Scenes/SampleScene.unity* Assets/_Scenes/ && mv Evolucion/Assets/Evolucion.unity* Assets/_Scenes/`
- [x] 2.4 Datos: `mkdir -p Assets/_Data/Eras && mv Evolucion/Assets/_Data/Eras/*.asset* Assets/_Data/Eras/`
- [x] 2.5 Settings URP: `mv Evolucion/Assets/Settings/* Assets/_Settings/`
- [x] 2.6 TutorialInfo: `mv Evolucion/Assets/TutorialInfo Assets/_TutorialInfo`
- [x] 2.7 MobileDependencyResolver: `mv Evolucion/Assets/MobileDependencyResolver Assets/MobileDependencyResolver`
- [x] 2.8 Resources + top-level: `mv Evolucion/Assets/Resources/* Assets/Resources/ && mv Evolucion/Assets/InputSystem_Actions.inputactions* Assets/ && mv Evolucion/Assets/Readme.asset* Assets/`

## Fase 3 — Eliminación del proyecto anidado

- [x] 3.1 `rm -rf Evolucion/` — eliminar todo el directorio del proyecto anidado
- [x] 3.2 Verificar que `Evolucion/` ya no existe

## Fase 4 — Post-migración en Unity

- [ ] 4.1 Abrir proyecto raíz en Unity 6000.4.10f1 (deja regenerar Library/)
- [ ] 4.2 Ir a File → Build Settings → agregar escenas desde `Assets/_Scenes/`
- [ ] 4.3 Verificar consola limpia: sin missing references, sin GUIDs duplicados
- [ ] 4.4 Verificar que los 5 Era*.asset están en `Assets/_Data/Eras/`
- [ ] 4.5 Si todo OK: `rm -rf Evolucion.BACKUP/`

## Rollback (si falla)

- [ ] R.1 `rm -rf Assets/_Scripts/Core Assets/_Scripts/Managers && cp -a Evolucion.BACKUP/* . && rm -rf Evolucion.BACKUP/`
