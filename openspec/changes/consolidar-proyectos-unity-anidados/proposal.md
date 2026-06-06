# Proposal: Consolidar proyectos Unity anidados

## Intent

Eliminar la duplicación entre dos proyectos Unity (raíz y anidado `Evolucion/`) que comparten la misma estructura pero tienen GUIDs distintos. El proyecto anidado es el real (contiene escenas, datos, settings con .meta); la raíz tiene scripts huérfanos sin .meta. Consolidar todo en la raíz para trabajar sobre un único proyecto.

## Scope

### In Scope

- Migrar todos los assets CON contenido real del proyecto anidado a la raíz, preservando sus GUIDs (.meta)
- Eliminar el directorio `Evolucion/` y todo su contenido
- Mantener `openspec/`, `.atl/`, `.gitignore` intactos

### Out of Scope

- Unificar `Packages/manifest.json` o `ProjectSettings/` — la raíz gobierna
- Merge de código duplicado o refactor — los .cs son idénticos, solo se consolidan físicamente
- Migración de `Library/` — Unity regenera al abrir el proyecto

## Capabilities

Este cambio es puramente estructural (refactor de proyecto Unity). No hay cambios a nivel de spec.

### New Capabilities

None.

### Modified Capabilities

None.

## Approach

Fase 0 — Backup: `cp -a Evolucion Evolucion.BACKUP/`
Fase 1 — Limpiar raíz: borrar scripts huérfanos (sin .meta)
Fase 2 — Mover assets del anidado → raíz (con `mv`, preservando .meta)
Fase 3 — Eliminar `Evolucion/` completo
Fase 4 — Abrir en Unity, regenerar `EditorBuildSettings`, verificar

## Affected Areas

| Area | Impact | Description |
|------|--------|-------------|
| `Assets/_Scripts/Core/` | Replaced | Borrar 2 .cs huérfanos, mover 2 .cs + .meta desde anidado |
| `Assets/_Scripts/Managers/` | Replaced | Borrar EraManager.cs huérfano, mover .cs + .meta desde anidado |
| `Assets/_Scripts/Systems/` | Created | Subdirs Automation/, Crafting/, etc. (vacíos, con .meta) |
| `Assets/_Scripts/UI/` | Created | Subdirs HUD/, Menus/, Popups/, Widgets/ (vacíos, con .meta) |
| `Assets/_Scenes/` | Created | Main.unity, SampleScene.unity, Evolucion.unity (con .meta) |
| `Assets/_Data/Eras/` | Created | 5 Era*.asset + .meta |
| `Assets/_Settings/` | Created | URP pipeline assets (PC_RPAsset, etc.) |
| `Assets/_TutorialInfo/` | Created | Readme.cs, Editor/, Icons/ |
| `Assets/MobileDependencyResolver/` | Created | Google resolver DLLs |
| `Assets/Resources/` | Updated | BillingMode.json + .meta |
| `Assets/InputSystem_Actions.inputactions` | Created | Input bindings + .meta |
| `Evolucion/` | Deleted | Directorio completo (proyecto anidado) |

## Plan detallado

### Backup
```bash
cd /home/aarias/Proyectos/Evolucion
cp -a Evolucion Evolucion.BACKUP
```

### Fase 1 — Limpiar raíz (scripts huérfanos sin .meta)
```bash
rm Assets/_Scripts/Core/EraDefinition.cs Assets/_Scripts/Core/GameManager.cs
rm Assets/_Scripts/Managers/EraManager.cs
```

### Fase 2 — Mover assets con .meta
```bash
# Scripts
mv Evolucion/Assets/_Scripts/Core/   Assets/_Scripts/Core/
mv Evolucion/Assets/_Scripts/Managers/ Assets/_Scripts/Managers/
mv Evolucion/Assets/_Scripts/Systems/  Assets/_Scripts/Systems/
mv Evolucion/Assets/_Scripts/UI/      Assets/_Scripts/UI/

# Escenas → _Scenes
mkdir -p Assets/_Scenes
mv Evolucion/Assets/Scenes/_Scenes/Main.unity*    Assets/_Scenes/
mv Evolucion/Assets/Scenes/SampleScene.unity*     Assets/_Scenes/
mv Evolucion/Assets/Evolucion.unity*              Assets/_Scenes/

# Datos
mkdir -p Assets/_Data/Eras
mv Evolucion/Assets/_Data/Eras/*.asset*            Assets/_Data/Eras/

# Settings
mv Evolucion/Assets/Settings/*                     Assets/_Settings/

# TutorialInfo
mv Evolucion/Assets/TutorialInfo/                  Assets/_TutorialInfo/

# MobileDependencyResolver
mv Evolucion/Assets/MobileDependencyResolver/      Assets/MobileDependencyResolver/

# Resources
mv Evolucion/Assets/Resources/*                    Assets/Resources/

# Top-level
mv Evolucion/Assets/InputSystem_Actions.inputactions* Assets/
mv Evolucion/Assets/Readme.asset*                  Assets/
```

### Fase 3 — Eliminar anidado
```bash
rm -rf Evolucion/
```

### Fase 4 — Post-migración en Unity
1. Abrir proyecto raíz en Unity 6000.4.10f1
2. Unity regenera `Library/` y asigna los GUIDs preservados por los .meta movidos
3. Ir a `File → Build Settings` y agregar escenas desde `Assets/_Scenes/`
4. Verificar que `EditorBuildSettings.asset` se actualice correctamente
5. Verificar que no haya referencias rotas (consola limpia)
6. Si hay warnings de GUIDs duplicados, Unity reportará el conflicto

## Riesgos

| Riesgo | Probabilidad | Mitigación |
|--------|-------------|------------|
| GUID duplicado al mover sobre .meta existente | Baja | Los scripts huérfanos no tienen .meta; las carpetas vacías en raíz tienen .meta pero son reemplazables |
| Referencias rotas en escenas | Baja | Escenas referencian GUIDs → si los .meta se mueven, los GUIDs viajan con los archivos |
| Proyecto raíz no abre por config faltante | Media | URP assets se migran; `ProjectSettings/` de raíz debe ser compatible; si no abre, restaurar backup |
| La raíz no tenía .sln/.csproj | Baja | Unity los regenera al abrir |

## Rollback Plan

Si Unity no abre o hay errores irrecuperables:

```bash
# Restaurar desde backup
rm -rf Assets/_Scripts/Core Assets/_Scripts/Managers
cp -a Evolucion.BACKUP/* .
rm -rf Evolucion.BACKUP/
```

Si solo un asset específico da error, restaurar ese archivo + .meta desde `Evolucion.BACKUP/Assets/`.

## Dependencies

Ninguna. Operación puramente local de sistema de archivos.

## Success Criteria

- [ ] Proyecto raíz abre en Unity sin errores (consola limpia)
- [ ] Escenas cargan sin missing references
- [ ] Los 5 ScriptableObjects de Era aparecen en Assets/_Data/Eras/
- [ ] Build Settings tiene las 3 escenas registradas
- [ ] `Evolucion/` y `Evolucion.BACKUP/` no existen (backup eliminado tras verificación)
