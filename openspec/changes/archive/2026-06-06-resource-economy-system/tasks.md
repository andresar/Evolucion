# Tasks: Resource Economy System

## Review Workload Forecast

| Field | Value |
|-------|-------|
| Estimated changed lines | ~400 (200 tests + 200 impl) |
| 400-line budget risk | Medium |
| Chained PRs recommended | No |
| Suggested split | Single PR |
| Delivery strategy | ask-on-risk |

Decision needed before apply: Yes
Chained PRs recommended: No
Chain strategy: size-exception
400-line budget risk: Medium

## Phase 1: RED — Tests First (Strict TDD)

- [ ] 1.1 Create `EconomySystemTests.cs` with `[TestFixture]`, using `Evolucion.Tests.EditMode` namespace
- [ ] 1.2 Test: `Init_EraDefinition_MapsAllResources` — create `EraDefinition` with known values, assert `GetAmount` matches for all 5 resources
- [ ] 1.3 Test: `Add_IncrementsAmount` — `Init`, `Add(5)` → assert `GetAmount == previous + 5`
- [ ] 1.4 Test: `Remove_DecrementsAmount` — `Init` with 10, `Remove(3)` → assert `GetAmount == 7`
- [ ] 1.5 Test: `Remove_Insufficient_ReturnsFalse` — `Init` with 2, `Remove(5)` → false, amount unchanged
- [ ] 1.6 Test: `CanAfford_ValidCost_ReturnsTrue` / `CanAfford_Excessive_ReturnsFalse` — `Init` 10 each, test both
- [ ] 1.7 Test: `OnResourcesChanged_FiresOnAdd` — subscribe, `Add`, verify correct `ResourceType` and positive delta
- [ ] 1.8 Test: `OnResourcesChanged_FiresOnRemove` — subscribe, `Remove`, verify correct type and negative delta

## Phase 2: Foundation — Core Types

- [ ] 2.1 Create `Core/ResourceType.cs` — enum: `Food, Wood, Stone, Gold, Population`
- [ ] 2.2 Create `Core/ResourceAmount.cs` — struct: `ResourceType Type` + `int Amount`
- [ ] 2.3 Expand `IEconomySystem` in `ISystem.cs` — add `Init(EraDefinition)`, `GetAmount`, `Add`, `Remove`, `CanAfford`, `event Action<ResourceType, int> OnResourcesChanged`
- [ ] 2.4 Add `startingWood` and `startingStone` (int, default 0) to `EraDefinition.cs`

## Phase 3: GREEN — EconomySystem Implementation

- [ ] 3.1 Create `Systems/Economy/EconomySystem.cs` — class `EconomySystem : BaseSystem, IEconomySystem`
- [ ] 3.2 Implement `Init(EraDefinition)` — map era fields to `Dictionary<ResourceType, int>`, guard population ≥ 1, others ≥ 0
- [ ] 3.3 Implement `GetAmount`, `Add` (amount > 0), `Remove` (return false if insufficient), `CanAfford` (no side effects)
- [ ] 3.4 Implement `OnResourcesChanged` event — fire on each `Add`/`Remove` with delta

## Phase 4: Integration — Event Wiring

- [ ] 4.1 Add `public event Action<EraDefinition> OnEraLoaded` to `EraManager.cs`; invoke in `LoadEra` after current logic
- [ ] 4.2 Wire `GameManager.cs` — in `Start()`, init `EconomySystem.Init(currentEra)` and subscribe `EraManager.OnEraLoaded` to re-init

## Phase 5: UI — Resource HUD Widget

- [ ] 5.1 Add `"Evolucion.Systems"` to `Evolucion.UI.asmdef` references
- [ ] 5.2 Create `UI/HUD/ResourceHUDWidget.cs : BaseUIWidget` — `[SerializeField] IEconomySystem _economy`, display for all 5 resources
- [ ] 5.3 Subscribe to `OnResourcesChanged` in `Show()`, unsubscribe in `Hide()`
- [ ] 5.4 Override `Refresh()` — read all 5 amounts, update display text
