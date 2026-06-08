# Proposal: UI HUD — Mejoras Visuales

## Intent

HUD actual usa texto plano: "Food: X  Wood: X…" y "Health: X / Hunger: X / Morale: X". Sin íconos ni barras es lento de leer. Mejorar claridad visual, accesibilidad (colorblind-friendly) y pulido sin cambiar mecánicas.

## Scope

### In Scope
- ResourceHUDWidget: icono + texto por recurso, fondo semi-transparente
- SurvivalHUDWidget: Sliders reemplazan Text, con fill + label + número
- EraHUDWidget: nuevo widget con nombre, icono y color (desde EraDefinition)
- Gemini image prompt para 5 iconos + sprites UI
- Assets a `_Art/Sprites/Icons/` y `_Art/Sprites/UI/`
- PlayMode tests adaptados

### Out of Scope
- Menú principal, crafting, inventory, popups, animaciones, sonidos
- Cambios en sistemas Economy/Survival

## Capabilities

Sin cambios a nivel spec — solo presentación visual.

### New Capabilities
None — EraHUDWidget es UI de solo lectura.

### Modified Capabilities
None — `economy` y `survival` no cambian interfaz ni comportamiento.

## Approach

1. **ResourceHUDWidget**: `ResourceEntry[]` (icon Image + amount Text + ResourceType). `Refresh()` itera y setea. Panel con bg semi-transparente.
2. **SurvivalHUDWidget**: `Slider + Text` pares. Event handlers setean `.value` y label. Max desde EraDefinition.
3. **EraHUDWidget**: suscribe a `EraManager.OnEraLoaded`. Muestra `era.icon`, `era.eraName`, aplica `era.uiColor`.
4. **Gemini prompt**: optimizado por recurso (apple, log, rock, coin, people) con estilo base. Referencia en change.
5. **Assets**: íconos → `_Art/Sprites/Icons/`, sprites UI → `_Art/Sprites/UI/`. Referenciados desde prefabs.

## Affected Areas

| Area | Impact |
|------|--------|
| `UI/HUD/ResourceHUDWidget.cs` | Modified |
| `UI/HUD/SurvivalHUDWidget.cs` | Modified |
| `UI/HUD/EraHUDWidget.cs` | New |
| `_Art/Sprites/Icons/` | New |
| `_Art/Sprites/UI/` | New |
| `Tests/PlayMode/` | Modified |

## Risks

| Risk | Likelihood | Mitigation |
|------|------------|------------|
| Assets no llegan | Med | Fallback a texto+color |
| Prefabs se rompen al cambiar tipos | Med | Renombrar fields, no reciclar |

## Rollback Plan

Revert commits. Prefabs HUD restaurados. Assets nuevos inertes. Sin migración.

## Dependencies

Ninguna. Assets generables en paralelo.

## Success Criteria

- [ ] ResourceHUDWidget: icono + cantidad por recurso, formas+colores distinguibles
- [ ] SurvivalHUDWidget: Sliders Health(rojo), Hunger(naranja), Morale(azul/verde)
- [ ] EraHUDWidget: nombre, icono y color de era actual visibles
- [ ] PlayMode tests compilan y pasan
- [ ] Assets en `_Art/Sprites/` referenciados desde prefabs
