# Proposal: Survival System + UI

## Intent

El core loop necesita presión de supervivencia: la población consume comida cada tick. Sin comida suficiente, sube el hambre y baja la salud. Esto da contexto económico a los recursos y motiva al jugador a producir comida.

## Scope

### In Scope
- Expandir `ISurvivalSystem` con Health/Hunger/Morale + Tick() + eventos
- `SurvivalSystem : BaseSystem` en `Systems/Survival/` — consume Food via `IEconomySystem`
- `SurvivalHUDWidget : BaseUIWidget` en `UI/HUD/` — Health bar, Hunger bar, Morale
- GameManager wiring: inicializar y tickear SurvivalSystem
- `EraDefinition`: campos opcionales `startingHealth`, `maxHunger`, `foodConsumptionRate`
- EditMode + PlayMode tests (strict TDD)

### Out of Scope
- Muerte de población como mecánica, curación, buffs, eventos narrativos, save/load

## Capabilities

### New
- `survival`: salud, hambre, moral de la población, consumo periódico de comida

### Modified
None

## Approach

1. **ISurvivalSystem**: expandir con `Health`, `Hunger`, `Morale` (int), `Tick()`, eventos `OnHealthChanged`, `OnHungerChanged`, `OnMoraleChanged`.
2. **SurvivalSystem**: `Tick()` resta Food vía `IEconomySystem.Remove(Food)`; si falla → `Hunger++`; si `Hunger >= maxHunger` → `Health--` (clamped >= 0).
3. **GameManager**: busca SurvivalSystem en `OnEraLoaded`, llama `Tick()` en Update vía coroutine.
4. **SurvivalHUDWidget**: se suscribe a eventos del sistema, muestra Health/Hunger/Morale en barras o texto.
5. **Tests**: que consume food, que aumenta hunger sin food, que baja health al max hunger, que HUD se actualiza.

## Affected Areas

| Area | Impact | Description |
|------|--------|-------------|
| `Core/Interfaces/ISystem.cs` | Modified | Expandir ISurvivalSystem con métodos/eventos |
| `Systems/Survival/SurvivalSystem.cs` | New | Implementación con IEconomySystem |
| `UI/HUD/SurvivalHUDWidget.cs` | New | Widget HUD via eventos |
| `Core/GameManager.cs` | Modified | Wiring de SurvivalSystem + coroutine Tick |
| `Core/EraDefinition.cs` | Modified | Campos opcionales de supervivencia |
| `Tests/EditMode/SurvivalSystemTests.cs` | New | Unit tests |
| `Tests/PlayMode/SurvivalHUDWidgetTests.cs` | New | PlayMode tests del HUD |

## Risks

| Risk | Likelihood | Mitigation |
|------|------------|------------|
| Dependencia Economy↔Survival | Low | Survival solo consume, no modifica Economy internamente |
| GameManager muy acoplado | Med | Mismo patrón Find genérico que EconomySystem |

## Rollback Plan

Revert commits en orden inverso. Borrar SurvivalSystem.cs, SurvivalHUDWidget.cs, tests nuevos. Revertir ISystem.cs, GameManager.cs, EraDefinition.cs. Sin migración de datos.

## Dependencies

- `IEconomySystem` operativo antes que `SurvivalSystem.Tick()`

## Success Criteria

- [ ] SurvivalSystem consume Food de EconomySystem en cada Tick
- [ ] Sin Food suficiente, Hunger aumenta por Tick
- [ ] Hunger >= maxHunger reduce Health
- [ ] Eventos OnHealthChanged/OnHungerChanged/OnMoraleChanged se disparan
- [ ] SurvivalHUDWidget muestra stats y se actualiza via eventos
- [ ] Todos los tests pasan (EditMode + PlayMode)
