# Design: Resource Economy System

## Technical Approach

Economy system as a `BaseSystem` MonoBehaviour in the Systems assembly with `Dictionary<ResourceType, int>` backing store. `IEconomySystem` interface expanded in Core with event-driven change notification. HUD widget subscribes to events. `EraManager` signals era loads.

## Architecture Decisions

### Decision: Core types placement
**Choice**: `ResourceType` enum + `ResourceAmount` struct in `Evolucion.Core`
**Rationale**: `EraDefinition` (the data source) is already in Core. Keeps primitive types in the lowest dependency tier.
**Alternatives**: New standalone assembly — overkill for two small types.

### Decision: IEconomySystem expansion in existing file
**Choice**: Add members to `IEconomySystem` in `Core/Interfaces/ISystem.cs`
**Rationale**: All system interfaces already co-exist in that file. Consistent with existing convention.
**Alternatives**: Separate file per interface — cleaner but inconsistent with current codebase.

### Decision: BaseSystem.Init() vs Init(EraDefinition)
**Choice**: Overload with `Init(EraDefinition era)` that calls `base.Init()`
**Rationale**: `BaseSystem.Init()` is parameterless and virtual. An overload preserves the original contract while accepting era data.
**Alternatives**: Modify BaseSystem to accept parameters — would break existing contract for all systems.

### Decision: Wood/Stone in EraDefinition
**Choice**: Add `startingWood`, `startingStone` to `EraDefinition`
**Rationale**: EconomySystem needs initial values for all 5 resources. Zero defaults maintain backward compatibility with existing assets.
**Alternatives**: Hardcode defaults in EconomySystem — less flexible; EraDefinition is the era configuration asset.

### Decision: UI.asmdef references Evolucion.Systems
**Choice**: Add `Evolucion.Systems` to `Evolucion.UI.asmdef` references
**Rationale**: HUD needs concrete reference to subscribe. Unity Inspector doesn't serialize interface fields reliably.
**Alternatives**: Service locator — more ceremony than justified.

## Data Flow

```
    EraManager ──→ OnEraLoaded(event) ──→ GameManager
         │                                       │
    CurrentEra                                   │
         │                                       ▼
         └────────────────── EconomySystem.Init(EraDefinition)
                                       │
                                  Dictionary<ResourceType,int>
                                       │
                                  OnResourcesChanged(event)
                                       │
                                       ▼
                                  ResourceHUDWidget.Refresh()
```

`GameManager.Start()` also calls `EconomySystem.Init(currentEra)` on boot.

## File Changes

| File | Action | Description |
|------|--------|-------------|
| `Core/ResourceType.cs` | Create | Enum: Food, Wood, Stone, Gold, Population |
| `Core/ResourceAmount.cs` | Create | Struct: ResourceType Type + int Amount |
| `Core/Interfaces/ISystem.cs` | Modify | Expand IEconomySystem with methods + event |
| `Core/EraDefinition.cs` | Modify | Add startingWood, startingStone (int, default 0) |
| `Core/GameManager.cs` | Modify | Init EconomySystem, wire EraManager.OnEraLoaded |
| `Systems/Economy/EconomySystem.cs` | Create | Dictionary-backed implementation |
| `UI/Evolucion.UI.asmdef` | Modify | Add Evolucion.Systems to references |
| `UI/HUD/ResourceHUDWidget.cs` | Create | Subscribe to event, display text |
| `Managers/EraManager.cs` | Modify | Add OnEraLoaded event, invoke in LoadEra |
| `Tests/EditMode/EconomySystemTests.cs` | Create | Unit tests (Strict TDD) |

## Interfaces / Contracts

```csharp
// In Core/Interfaces/ISystem.cs — expanded
public interface IEconomySystem
{
    void Init(EraDefinition era);
    int GetAmount(ResourceType type);
    void Add(ResourceType type, int amount);
    bool Remove(ResourceType type, int amount);     // false if insufficient
    bool CanAfford(ResourceAmount[] cost);
    event Action<ResourceType, int> OnResourcesChanged; // type, delta (+/-)
}
```

### EconomySystem contract
- **Init(era)**: Maps `era.startingFood→Food`, `era.startingWood→Wood`, `era.startingStone→Stone`, `era.startingGold→Gold`, `era.startingPopulation→Population`. Guards: population min 1, others min 0.
- **Add(type, amount)**: Increases. Amount MUST be > 0. Fires event with positive delta.
- **Remove(type, amount)**: Decreases if sufficient. Returns false if insufficient. Fires event with negative delta.
- **CanAfford(cost)**: Iterates cost array. Returns false if any resource falls short. No side effects.

### ResourceHUDWidget contract
- Overrides `Refresh()`: Reads all 5 amounts from IEconomySystem and formats display text.
- Subscribes to `OnResourcesChanged` on `Show()`, unsubscribes on `Hide()`.
- Holds `[SerializeField] private IEconomySystem _economy` — assigned via Inspector or GameManager.

## Testing Strategy

| Layer | What | Approach |
|-------|------|----------|
| Unit | Instantiation | New EconomySystem → assert dictionary is empty |
| Unit | Init loads EraDefinition | Create EraDefinition with known values → assert GetAmount matches |
| Unit | Add increments | Init, Add(5) → assert GetAmount == previous + 5 |
| Unit | Remove decrements | Init with 10, Remove(3) → assert GetAmount == 7 |
| Unit | Remove insufficient fails | Init with 2, Remove(5) → returns false, amount unchanged |
| Unit | CanAfford true/false | Init 10 each, valid cost → true; excessive → false |
| Unit | Event fires on Add | Init, Add → event received with correct type and positive delta |
| Unit | Event fires on Remove | Init, Remove → event received with correct type and negative delta |

Strict TDD: Tests written first, fail (red), then implementation (green). EditMode with NUnit.

## Open Questions

None.
