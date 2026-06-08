# Design: Fundación técnica — Assembly Definitions + Tests

## Technical Approach

Additive scaffolding: 10 archivos nuevos, 1 modificación menor al manifest. Los 3 scripts runtime existentes (`GameManager`, `EraDefinition`, `EraManager`) **no se tocan**. Se define la estructura de assemblies, contratos base e infraestructura de tests.

## Architecture Decisions

### Asmdef topology
| Option | Tradeoff | Decision |
|--------|----------|----------|
| Mono asmdef por capa | Control granular vs. simplicidad inicial | **4 runtime + 2 test** — las capas están claras y las carpetas ya existen |
| Test asmdef en `_Tests/` subcarpetas | Separa tests del runtime, `overrideReferences` para test framework | **EditMode y PlayMode** con test framework vía `overrideReferences` |
| `autoReferenced: false` en tests | Evita doble compilación | **Sí**, tests NO auto-referenciados |

### Interfaces en un solo archivo
| Option | Tradeoff | Decision |
|--------|----------|----------|
| 6 archivos individuales | Más ceremony, 0 lógica inicial | **ISystem.cs** con las 6 interfaces vacías — refactor cuando tengan comportamiento |
| Ubicación en Core/Interfaces/ | Convención estándar Unity/C# | **Sí** — separa contratos de implementación |

### Base classes con template method
| Option | Tradeoff | Decision |
|--------|----------|----------|
| Hooks virtuales vs. abstractos | Virtual permite override parcial | **Virtual** — cada sistema decidirá qué hooks implementar |
| BaseUIWidget en Core | Widgets pueden referenciar solo Core | **Sí** — UI conoce Core pero no Systems |

## Data Flow

```
                   ┌──────────────┐
                   │  Evolucion   │
                   │    .Core     │
                   │  (asmdef)    │
                   │              │
                   │ Interfaces   │
                   │ BaseSystem   │
                   │ BaseUIWidget │
                   │ GameManager  │
                   │ EraDefinition│
                   └──────┬───────┘
                          │ references
              ┌───────────┼───────────┐
              │           │           │
     ┌────────▼──┐ ┌─────▼──────┐ ┌──▼─────────┐
     │ .Managers │ │  .Systems  │ │    .UI     │
     │ (asmdef)  │ │  (asmdef)  │ │  (asmdef)  │
     │ EraManager│ │ (empty)    │ │ (empty)    │
     └───────────┘ └────────────┘ └────────────┘
              │           │           │
              └───────────┼───────────┘
                          │ references
                    ┌─────▼──────┐
                    │ .Tests     │
                    │ (EditMode  │
                    │ + PlayMode)│
                    └────────────┘
```

## File Changes

| File | Action | Description |
|------|--------|-------------|
| `Assets/_Scripts/Core/Evolucion.Core.asmdef` | Create | Runtime assembly, sin dependencias externas |
| `Assets/_Scripts/Managers/Evolucion.Managers.asmdef` | Create | Depende de Evolucion.Core |
| `Assets/_Scripts/Systems/Evolucion.Systems.asmdef` | Create | Depende de Evolucion.Core |
| `Assets/_Scripts/UI/Evolucion.UI.asmdef` | Create | Depende de Evolucion.Core + Evolucion.Managers |
| `Assets/_Scripts/Core/Interfaces/ISystem.cs` | Create | 6 interfaces vacías: `IEconomySystem`, `ISurvivalSystem`, `ICraftingSystem`, `ITechnologySystem`, `IAutomationSystem`, `IEducationSystem` — namespace `Evolucion.Core` |
| `Assets/_Scripts/Core/BaseSystem.cs` | Create | `abstract class BaseSystem : MonoBehaviour` con hooks virtuales `Init()`, `Tick()`, `Cleanup()` — namespace `Evolucion.Core` |
| `Assets/_Scripts/Core/BaseUIWidget.cs` | Create | `abstract class BaseUIWidget : MonoBehaviour` con hooks virtuales `Show()`, `Hide()`, `Refresh()` — namespace `Evolucion.Core` |
| `Assets/_Tests/EditMode/Evolucion.Tests.EditMode.asmdef` | Create | Test assembly, `overrideReferences` + nunit.framework + UnityEngine.TestRunner |
| `Assets/_Tests/PlayMode/Evolucion.Tests.PlayMode.asmdef` | Create | Test assembly, misma config que EditMode |
| `Assets/_Tests/EditMode/VerificationTests.cs` | Create | Smoke test (compilación), `CreateInstance<EraDefinition>()`, namespaces por reflection |
| `Packages/manifest.json` | Modify | Añadir `com.unity.test-framework: "1.6.0"` |

## Interfaces / Contracts

```csharp
// Assets/_Scripts/Core/Interfaces/ISystem.cs
namespace Evolucion.Core
{
    public interface IEconomySystem { }
    public interface ISurvivalSystem { }
    public interface ICraftingSystem { }
    public interface ITechnologySystem { }
    public interface IAutomationSystem { }
    public interface IEducationSystem { }
}
```

## Testing Strategy

| Layer | What | Approach |
|-------|------|----------|
| Smoke | Assemblies compilan y referencias correctas | Test existe → compila. `[Test]` vacío valida que el assembly se cargue |
| Unit | `ScriptableObject.CreateInstance` | Verificar que `EraDefinition` se instancia sin errors |
| Unit | Namespaces correctos | Reflection sobre assemblies cargados: `Evolucion.Core`, `Evolucion.Managers` existen |
| PlayMode | Smoke | Assembly existe y compila (sin escena requerida) |

## Migration / Rollout

No migration required. Additivo puro — los scripts existentes no cambian de carpeta ni namespace. Rollback: borrar asmdefs, `_Tests/`, interfaces, base classes, y revertir manifest.

## Open Questions

None — diseño directo desde proposal.
