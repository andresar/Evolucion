# Tasks: Survival System + UI

## Review Workload Forecast

| Field | Value |
|-------|-------|
| Estimated changed lines | ~305 |
| 400-line budget risk | Low |
| Chained PRs recommended | No |
| Suggested split | Single PR |
| Delivery strategy | exception-ok |

Decision needed before apply: No
Chained PRs recommended: No
Chain strategy: size-exception
400-line budget risk: Low

## Phase 1: Foundation — Interfaces + Data

- [x] 1.1 [RED] Write failing tests in `Assets/_Tests/EditMode/SurvivalSystemTests.cs`: Init accepts `EraDefinition` + `IEconomySystem`, exposes Health/Hunger/Morale
- [x] 1.2 [GREEN] Expand `ISurvivalSystem` in `Assets/_Scripts/Core/Interfaces/ISystem.cs`: add `Health`, `Hunger`, `Morale` (get), `Tick()`, `Init(EraDefinition, IEconomySystem)`, `OnHealthChanged`, `OnHungerChanged`, `OnMoraleChanged`
- [x] 1.3 [GREEN] Add `startingHealth=100`, `maxHunger=100`, `foodConsumptionRate=1` fields to `Assets/_Scripts/Core/EraDefinition.cs`

## Phase 2: Core — SurvivalSystem

- [x] 2.1 [RED] Extend failing tests: `Tick()` calls `economy.Remove(Food, rate)`, returns false → `Hunger++`, `Hunger >= maxHunger` → `Health--`, stats clamped, events fire
- [x] 2.2 [GREEN] Create `Assets/_Scripts/Systems/Survival/SurvivalSystem.cs`: `BaseSystem` subclass, coroutine TickLoop (`_tickInterval` default 1s), `Tick()` consumes Food via `IEconomySystem`, decays Hunger/Health, clamps `[0, max]`, fires 3 events
- [x] 2.3 [REFACTOR] Clean up coroutine lifecycle (start in `Init`, stop in `Cleanup`), validate edge cases

## Phase 3: UI + Wiring

- [x] 3.1 [RED] Write failing PlayMode tests in `Assets/_Tests/PlayMode/SurvivalHUDWidgetTests.cs`: widget shows Health/Hunger/Morale, updates on event fire, unsubscribes on hide
- [x] 3.2 [GREEN] Create `Assets/_Scripts/UI/HUD/SurvivalHUDWidget.cs`: `BaseUIWidget` subclass, `[SerializeField] BaseSystem` cast to `ISurvivalSystem`, subscribe in `Show()`, unsubscribe in `Hide()`, `Refresh()` updates display
- [x] 3.3 [GREEN] Wire `Assets/_Scripts/Core/GameManager.cs`: add `ISurvivalSystem` field, find in `OnEraLoaded`, call `Init(era, _economy)`

## Phase 4: Complete Tests

- [x] 4.1 [TEST] Add EditMode tests: multiple Ticks confirm clamping `[0, max]`, Morale starts at default but never modified in Tick, events fire exactly once per stat change
- [x] 4.2 [TEST] Add PlayMode tests: widget lifecycle (Show/Hide), handler attach/detach, null economy guard
