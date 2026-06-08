# Tasks: Fundación técnica — Assembly Definitions + Tests

## Review Workload Forecast

| Field | Value |
|-------|-------|
| Estimated changed lines | ~200 |
| 400-line budget risk | Low |
| Chained PRs recommended | No |
| Suggested split | Single PR |
| Delivery strategy | ask-on-risk |
| Chain strategy | size-exception |

Decision needed before apply: No
Chained PRs recommended: No
Chain strategy: size-exception
400-line budget risk: Low

### Suggested Work Units

Single PR — chaining no necesario.

## Phase 1: Foundation — Assembly Definitions

- [x] 1.1 Crear directorios `Assets/_Tests/EditMode/` y `Assets/_Tests/PlayMode/`
- [x] 1.2 Agregar `com.unity.test-framework` a `Packages/manifest.json`
- [x] 1.3 Crear `Assets/_Scripts/Core/Evolucion.Core.asmdef` — sin dependencias externas
- [x] 1.4 Crear `Assets/_Scripts/Managers/Evolucion.Managers.asmdef` — depende de Core
- [x] 1.5 Crear `Assets/_Scripts/Systems/Evolucion.Systems.asmdef` — depende de Core
- [x] 1.6 Crear `Assets/_Scripts/UI/Evolucion.UI.asmdef` — depende de Core + Managers
- [x] 1.7 Crear `Assets/_Tests/EditMode/Evolucion.Tests.EditMode.asmdef` — overrideReferences + test framework
- [x] 1.8 Crear `Assets/_Tests/PlayMode/Evolucion.Tests.PlayMode.asmdef` — misma config

## Phase 2: Core Contracts — Interfaces + Base Classes

- [x] 2.1 Crear `Assets/_Scripts/Core/Interfaces/ISystem.cs` — 6 interfaces vacías (`IEconomySystem`, `ISurvivalSystem`, `ICraftingSystem`, `ITechnologySystem`, `IAutomationSystem`, `IEducationSystem`) en namespace `Evolucion.Core`
- [x] 2.2 Crear `Assets/_Scripts/Core/BaseSystem.cs` — `abstract class BaseSystem : MonoBehaviour` con hooks virtuales `Init()`, `Tick()`, `Cleanup()` en namespace `Evolucion.Core`
- [x] 2.3 Crear `Assets/_Scripts/Core/BaseUIWidget.cs` — `abstract class BaseUIWidget : MonoBehaviour` con hooks virtuales `Show()`, `Hide()`, `Refresh()` en namespace `Evolucion.Core`

## Phase 3: Test Verification

- [x] 3.1 Crear `Assets/_Tests/EditMode/VerificationTests.cs` — smoke test: compilación de assemblies, `ScriptableObject.CreateInstance<EraDefinition>()`, reflection de namespaces (`Evolucion.Core`, `Evolucion.Managers`)

## Phase 4: Verificación Final

- [ ] 4.1 Unity compila sin errores (editor open/build)
- [ ] 4.2 EditMode tests pasan en Test Runner
- [ ] 4.3 PlayMode tests pasan en Test Runner
- [ ] 4.4 Scripts existentes (`GameManager`, `EraDefinition`, `EraManager`) intactos sin cambios
