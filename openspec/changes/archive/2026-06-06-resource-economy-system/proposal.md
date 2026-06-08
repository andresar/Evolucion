# Proposal: Sistema de Recursos (Economy)

## Intent

El core loop (sobrevivir → recolectar → progresar) necesita recursos como pilar. `EraDefinition` tiene valores iniciales pero no hay runtime que los gestione. Sin esto no hay crafting, tecnología ni automatización.

## Scope

### In Scope
- `ResourceType` enum (Food, Wood, Stone, Gold, Population) + `ResourceAmount` struct en Core
- `EconomySystem : BaseSystem, IEconomySystem` en Systems — Add, Remove, GetAmount, HasAmount, CanAfford, OnResourcesChanged
- `ResourceHUDWidget : BaseUIWidget` en UI
- Integración con eras: `Init()` recibe `EraDefinition` al cargar era
- Unit tests EditMode (Strict TDD)

### Out of Scope
- Income automático, población como mecánica de límite, desbloqueo por tecnología, save/load

## Capabilities

### New
- `resource-management`: agregar/remover/consultar/verificar costos + eventos de cambio

### Modified
None

## Approach

1. **Core**: `ResourceType` enum + `ResourceAmount` struct. `IEconomySystem` se expande con métodos.
2. **Systems**: `EconomySystem` con `Dictionary<ResourceType,int>` interno. `Init()` carga desde `EraDefinition`.
3. **UI**: `ResourceHUDWidget` se suscribe a `OnResourcesChanged`.
4. **Wiring**: `GameManager.Start()` → `EconomySystem.Init(currentEra)`. `EraManager` dispara evento al cargar era.

## Affected Areas

| Area | Impact | Description |
|------|--------|-------------|
| `Core/Interfaces/ISystem.cs` | Modified | IEconomySystem gets method signatures |
| `Core/ResourceType.cs` | New | Enum: Food, Wood, Stone, Gold, Population |
| `Core/ResourceAmount.cs` | New | Struct: ResourceType + amount |
| `Systems/Economy/EconomySystem.cs` | New | Implementation |
| `UI/HUD/ResourceHUDWidget.cs` | New | HUD display |
| `Managers/EraManager.cs` | Modified | Event on era load |
| `Core/GameManager.cs` | Modified | Init wiring |
| `Tests/EditMode/EconomySystemTests.cs` | New | Unit tests |

## Risks

| Risk | Mitigation |
|------|------------|
| Acoplamiento con EraManager | Eventos, no references directas |
| UI desactualizada | Test verifica que Add/Remove disparan el evento |
| Population como recurso especial | Solo Add/Remove vía métodos específicos, no vía CanAfford |

## Rollback Plan

Revert commits en orden inverso: borrar archivos nuevos, revertir cambios en `ISystem.cs`, `EraManager.cs`, `GameManager.cs`. Sin migración de datos.

## Dependencies

- `EraManager` debe estar listo antes que `EconomySystem.Init()`
- `BaseSystem`, `BaseUIWidget`, `IEconomySystem` ya existen

## Success Criteria

- [ ] EconomySystem se inicializa con valores de EraDefinition
- [ ] Add/Remove/CanAfford funcionan correctamente
- [ ] Evento OnResourcesChanged se dispara en cada modificación
- [ ] ResourceHUDWidget refleja cambios en tiempo real
- [ ] Todos los tests (existentes + nuevos) pasan en EditMode
