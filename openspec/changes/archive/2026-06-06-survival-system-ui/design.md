# Design: Survival System + UI

## Technical Approach

Follow EconomySystem pattern: expand `ISurvivalSystem` in Core, implement `SurvivalSystem : BaseSystem, ISurvivalSystem` in Systems/Survival/, wire via GameManager in `OnEraLoaded`, add `SurvivalHUDWidget` in UI/HUD/ subscribing to system events.

## Architecture Decisions

### How SurvivalSystem receives IEconomySystem

| Opción | Trade-off |
|--------|-----------|
| FindObjectsByType auto-discovery | Dependency oculta, difícil de testear |
| Init injection via GameManager | Explícito, testeable, mismo patrón existente |

**Decisión**: Init injection. `SurvivalSystem.Init(EraDefinition, IEconomySystem)`. GameManager pasa la referencia de economy que ya tiene. Coincide con el patrón `EconomySystem.Init(EraDefinition)` pero con la dependencia explícita.

### Tick mechanism

| Opción | Trade-off |
|--------|-----------|
| GameManager Update → Tick() | GameManager conoce timing, acopla |
| Coroutine en SurvivalSystem | Autocontenido, intervalo configurable |
| Coroutine en GameManager | Orquestador dirige, pero agrega coupling |

**Decisión**: Coroutine autogestionada en `SurvivalSystem`. Arranca en `Init()`, frena en `Cleanup()`. `_tickInterval` serializado (default 1s). SRP limpio — el sistema dueño de su timing.

### Events

| Opción | Trade-off |
|--------|-----------|
| Eventos propios en ISurvivalSystem | Mismo patrón que IEconomySystem |
| EraEvents estático | Contamina el bus cross-system |
| Ambos | Redundante |

**Decisión**: Eventos propios en `ISurvivalSystem`: `OnHealthChanged`, `OnHungerChanged`, `OnMoraleChanged`.

### Valores clamped

**Decisión**: Health clamp [0, startingHealth], Hunger clamp [0, maxHunger], Morale clamp [0, 100]. Previene bugs de UI en bordes.

## Data Flow

```
EraDefinition ──→ GameManager.OnEraLoaded()
                        │
                        ├──→ economy.Init(era)
                        └──→ survival.Init(era, economy)
                                  │
                                  └── Coroutine cada N seg → Tick()
                                        │
                                        ├── economy.Remove(Food, rate)?
                                        │     └── false → Hunger += perTick
                                        │           └── Hunger >= maxHunger
                                        │                 → Health -= 1
                                        │
                                        └── Fire eventos ──→ SurvivalHUDWidget.Refresh()
```

Morale expuesta en interface pero sin modificar en Tick (placeholder para futuro narrativo/eventos).

## File Changes

| File | Acción | Descripción |
|------|--------|-------------|
| `Core/Interfaces/ISystem.cs` | Modify | Expandir ISurvivalSystem: Health/Hunger/Morale (get), Tick(), Init(), 3 eventos |
| `Systems/Survival/SurvivalSystem.cs` | Create | Coroutine TickLoop, consumo Food vía IEconomySystem, decay stats, eventos |
| `UI/HUD/SurvivalHUDWidget.cs` | Create | Suscripción a eventos ISurvivalSystem, Sliders/Text display |
| `Core/GameManager.cs` | Modify | Add ISurvivalSystem field, find + call Init() en OnEraLoaded |
| `Core/EraDefinition.cs` | Modify | Add `startingHealth=100`, `maxHunger=100`, `foodConsumptionRate=1` |
| `Systems/Survival/SurvivalSystemTests.cs` | Create | EditMode unit tests (mock IEconomySystem) |
| `UI/HUD/SurvivalHUDWidgetTests.cs` | Create | PlayMode integration tests |

## Interfaces / Contracts

```csharp
// En ISystem.cs, namespace Evolucion.Core
public interface ISurvivalSystem
{
    int Health { get; }
    int Hunger { get; }
    int Morale { get; }
    void Tick();
    void Init(EraDefinition era, IEconomySystem economy);
    event Action<int> OnHealthChanged;
    event Action<int> OnHungerChanged;
    event Action<int> OnMoraleChanged;
}
```

SurvivalHUDWidget expone vía Inspector el `BaseSystem` con cast a `ISurvivalSystem` (mismo patrón que ResourceHUDWidget con EconomySystem).

## Testing Strategy

| Layer | Qué | Cómo |
|-------|-----|------|
| EditMode | Tick consume Food | Mock IEconomySystem, Tick, verify Remove llamado |
| EditMode | Hunger aumenta sin Food | Remove retorna false, assert Hunger++ |
| EditMode | Health baja en max Hunger | Hunger ≥ maxHunger, assert Health-- |
| EditMode | Stats clamped | Múltiples Ticks, verificar [0, max] |
| EditMode | Eventos disparan | Suscribirse, Tick, assert invocation |
| PlayMode | HUD se actualiza | Instanciar widget, fire evento, assert UI |
| PlayMode | Subscribe/unsubscribe | Show/Hide, verificar handler attached |

Mocking para EditMode: test double manual de `IEconomySystem` (interface simple, sin mocking framework).

## Migration / Rollout

Sin migración. Nuevos campos en EraDefinition tienen defaults — assets existentes siguen siendo válidos.

## Open Questions

- [ ] ¿Dónde crear los tests? No existe carpeta Tests. Propongo `_Scripts/Systems/Survival/Editor/` + `_Scripts/UI/HUD/Editor/` con test asmdefs, o top-level `Assets/Tests/` con sus propios asmdefs. La decisión afecta el orden de implementación.
- [ ] ¿TickInterval fijo o configurable por era? Si es por era, agregar campo a EraDefinition. Si fijo, `[SerializeField]` en SurvivalSystem.
