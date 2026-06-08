# Proposal: Fundación técnica — Assembly Definitions + Tests

## Intent

Proyecto sin asmdefs → compilado monolítico (`Assembly-CSharp.dll`), sin tests posibles, sin contratos entre capas. Los 6 sistemas y UI existen como carpetas vacías. Se necesita la base técnica para desarrollo paralelo con strict TDD.

## Scope

### In Scope
- 4 asmdefs runtime: `Evolucion.Core`, `.Managers`, `.Systems`, `.UI`
- 2 asmdefs test: `Evolucion.Tests.EditMode`, `.PlayMode`
- Carpetas `Assets/_Tests/EditMode/` y `PlayMode/`
- Interfaces base vacías por sistema (`IEconomySystem`, etc.)
- Clases base `BaseSystem` y `BaseUIWidget` en Core
- Test de verificación: compilación + instanciación `ScriptableObject` + namespaces
- Scripts existentes SIN modificar

### Out of Scope
- Lógica de sistemas, escenas, prefabs, CI/CD

## Capabilities

### New Capabilities
- `assembly-structure`: ensamblados y dependencias
- `testing-foundation`: infraestructura de tests

### Modified Capabilities
None

## Approach

1. **Asmdefs**: `Core` → sin dependencias runtime. `Managers` → Core. `Systems` → Core. `UI` → Core + Managers. Tests → todos los runtime.
2. **Interfaces**: `ISystem.cs` en `Core/Interfaces/` con 6 interfaces vacías.
3. **Bases**: `BaseSystem : MonoBehaviour`, `BaseUIWidget : MonoBehaviour` con hooks virtuales.
4. **Test**: `CreateInstance<EraDefinition>()` + assert + reflection de namespaces.

## Affected Areas

| Area | Impact |
|------|--------|
| `Assets/_Scripts/Core/` | +4 files (asmdef, ISystem, BaseSystem, BaseUIWidget) |
| `Assets/_Scripts/Managers/` | +1 asmdef |
| `Assets/_Scripts/Systems/` | +1 asmdef |
| `Assets/_Scripts/UI/` | +1 asmdef |
| `Assets/_Tests/EditMode/` | +asmdef + VerificationTests.cs |
| `Assets/_Tests/PlayMode/` | +asmdef |

## Risks

| Risk | Likelihood | Mitigation |
|------|------------|------------|
| Asmdef rompe referencias | Medium | Scripts ya están en carpetas destino; asmdef autoincluye |
| Test framework ausente | Low | Agregar al manifest |
| PlayMode no arranca sin escena | Low | Smoke test sin escena |

## Rollback Plan

Borrar asmdefs creados y `_Tests/`. Los scripts runtime existentes no se tocan. Los archivos nuevos en Core (interfaces, bases) se eliminan.

## Dependencies

- `com.unity.test-framework` (si no está presente)

## Success Criteria

- [ ] Todos los assemblies compilan sin errores
- [ ] `ScriptableObject.CreateInstance<EraDefinition>()` pasa en test
- [ ] Test de verificación pasa (namespaces correctos)
- [ ] Los 3 scripts existentes funcionan sin cambios
