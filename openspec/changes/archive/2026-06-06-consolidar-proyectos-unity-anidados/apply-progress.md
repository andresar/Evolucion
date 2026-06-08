# Apply Progress: consolidar-proyectos-unity-anidados

## Fases ejecutadas ✅

| Fase | Status |
|------|--------|
| Fase 0 — Backup | ✅ `Evolucion.BACKUP/` (34,966 archivos) |
| Fase 1 — Limpieza raíz | ✅ Eliminados Core, Managers, Systems, UI huérfanos |
| Fase 2 — Migración assets | ✅ 8 subfases completas con .meta preservados |
| Fase 3 — Eliminar anidado | ✅ `Evolucion/` eliminado |
| Post-apply — Git | ✅ `git init` + commit inicial (161 files, 11,622 líneas) |

## Verificación post-apply ✅

- [x] `Evolucion/` eliminado
- [x] `Evolucion.BACKUP/` existe (no borrar hasta verificar en Unity)
- [x] `Assets/_Scripts/Core/` — EraDefinition.cs + GameManager.cs con .meta
- [x] `Assets/_Scripts/Managers/` — EraManager.cs con .meta
- [x] `Assets/_Scripts/Systems/` — 6 subdirs con .meta
- [x] `Assets/_Scripts/UI/` — 4 subdirs con .meta
- [x] `Assets/_Scenes/` — Main.unity, Evolucion.unity, SampleScene.unity con .meta
- [x] `Assets/_Data/Eras/` — 5 Era*.asset con .meta
- [x] `Assets/_Settings/` — 7 URP assets con .meta
- [x] `Assets/_TutorialInfo/` con .meta
- [x] `Assets/MobileDependencyResolver/` con .meta
- [x] `Assets/Resources/` con .meta
- [x] `openspec/` y `.atl/` intactos
- [x] `.gitignore` actualizado con `Evolucion.BACKUP/`
- [x] Git inicializado + commit inicial

## Desviaciones del diseño

- `Core.meta`, `Managers.meta` y otros .meta de directorio requirieron mv separado
- `TutorialInfo.meta` renombrado a `_TutorialInfo.meta`
- `Assets/Resources/` no existía en raíz, se creó con mkdir

## Pendiente — Fase 4 (requiere abrir Unity)

- [x] Abrir proyecto raíz en Unity 6000.4.10f1
- [x] File → Build Profiles → agregar escenas desde `Assets/_Scenes/`
- [x] Verificar consola limpia (solo warning de Input Manager, preexistente)
- [x] Verificar que los 5 Era*.asset están en `Assets/_Data/Eras/`
- [x] Backup eliminado: `Evolucion.BACKUP/`
