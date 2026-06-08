# Design: UI HUD — Mejoras Visuales

## Technical Approach

Evolución del HUD de texto plano a diseño visual con iconos y barras. Sin tocar la lógica de Economy/Survival — solo se extiende `ISurvivalSystem` con dos propiedades read-only para los max values de Sliders.

Tres refactores paralelos: **ResourceHUDWidget** (struct array + iconos), **SurvivalHUDWidget** (Sliders reemplazan Text), **EraHUDWidget** (nuevo). Assets de iconos referenciados desde prefabs; fallback a solo texto si las imágenes no están asignadas.

## Architecture Decisions

### Decision: Slider max values

| Option | Tradeoff | Decisión |
|--------|----------|----------|
| Hardcodear constantes (100) | Ignora max por era, slider no escala con eras futuras | ❌ |
| Pasar EraDefinition al widget | Acopla widget al sistema de eras | ❌ |
| Añadir MaxHealth/MaxHunger a ISurvivalSystem | API mínima readonly, valores ya existen en SurvivalSystem como campos privados | ✅ |

**Rationale**: Los valores ya existen (`_startingHealth`, `_maxHunger`). Exponerlos readonly no cambia comportamiento. Morale.max = 100 hardcodeado (es constante en SurvivalSystem).

### Decision: ResourceEntry serializable struct

| Option | Tradeoff | Decisión |
|--------|----------|----------|
| Struct array \[Serializable\] | Inspector-configurable, fácil añadir/quitar recursos, fallback si Image.sprite es null | ✅ |
| Dictionary<ResourceType, Entry> | No serializable en Inspector | ❌ |
| Clase por recurso (5 fields) | Cerrado, más boilerplate | ❌ |

**Rationale**: Array serializable permite al diseñador agregar/ocultar recursos sin recompilar.

### Decision: EraHUDWidget subscription

| Option | Tradeoff | Decisión |
|--------|----------|----------|
| EraEvents.OnEraLoaded (static bus) | Desacoplado, ya existe, asmdef referencia Core | ✅ |
| EraManager.OnEraLoaded directo | Acopla a Manager específico | ❌ |

### Decision: Slider colors

| Option | Tradeoff | Decisión |
|--------|----------|----------|
| Color en prefab | Flexible para iteración visual sin recompilar | ✅ |
| SetColor programático | Lógica extra innecesaria | ❌ |

## Data Flow

```
[EconomySystem]
  OnResourcesChanged(type, int)
       │
       ▼
[ResourceHUDWidget.Refresh()]
  foreach entry: entry.amount.text = _economy.GetAmount(entry.type).ToString()

[SurvivalSystem]
  OnHealthChanged(int) / OnHungerChanged(int) / OnMoraleChanged(int)
       │
       ▼
[SurvivalHUDWidget]
  healthSlider.value = health; healthValueText.text = health.ToString()

[EraManager.LoadEra()]
  → EraEvents.NotifyEraLoaded(era)
       │
       ▼
[EraHUDWidget]
  eraNameText.text = era.eraName
  eraIcon.sprite = era.icon
  // aplicar era.uiColor al color del texto/icono
```

## File Changes

| File | Action | Description |
|------|--------|-------------|
| `Core/Interfaces/ISystem.cs` | Modify | Añadir `MaxHealth`, `MaxHunger` a `ISurvivalSystem` |
| `Systems/Survival/SurvivalSystem.cs` | Modify | Implementar propiedades nuevas (`_startingHealth`, `_maxHunger`) |
| `UI/HUD/ResourceHUDWidget.cs` | Modify | `ResourceEntry[]` reemplaza `_resourceText`, Refresh iterativo |
| `UI/HUD/SurvivalHUDWidget.cs` | Modify | 3 Sliders + valueTexts reemplazan Text planos |
| `UI/HUD/EraHUDWidget.cs` | Create | Widget era: icon + name + color via EraEvents |
| `_Tests/PlayMode/SurvivalHUDWidgetTests.cs` | Modify | Text → Slider assertions, maxValue checks |
| `_Tests/PlayMode/EraHUDWidgetTests.cs` | Create | Tests para widget de era |
| `_Art/Sprites/Icons/` | Add | 5 iconos recurso (generados por usuario con Gemini) |
| `_Art/Sprites/UI/` | Add | Sprites UI (slider fills, panel bg) |

## Interfaces / Contracts

```csharp
// ISystem.cs — añadir a ISurvivalSystem
public interface ISurvivalSystem
{
    int Health { get; }
    int Hunger { get; }
    int Morale { get; }
    int MaxHealth { get; }   // NEW
    int MaxHunger { get; }   // NEW
    // Tick, Init, events sin cambios
}

// ResourceHUDWidget — struct anidada [Serializable]
[Serializable]
public struct ResourceEntry
{
    public Image icon;           // opcional — fallback a solo texto
    public Text amount;
    public ResourceType resourceType;
    public Text label;           // opcional, puede ser null
}

// SurvivalHUDWidget — nuevos fields (reemplazan Text)
[SerializeField] private Slider _healthSlider;
[SerializeField] private Slider _hungerSlider;
[SerializeField] private Slider _moraleSlider;
[SerializeField] private Text _healthValueText;  // muestra "100"
[SerializeField] private Text _hungerValueText;
[SerializeField] private Text _moraleValueText;
```

## Testing Strategy

| Test | What | How |
|------|------|-----|
| ResourceHUDWidget | Show actualiza cada ResourceEntry | Crear 2 entries con mock economy, Show, assert amount.text |
| SurvivalHUDWidget | Slider.value se actualiza con eventos | Tick sin food, assert hungerSlider.value == 1 |
| SurvivalHUDWidget max values | Slider.maxValue = ISurvivalSystem.MaxHealth | Init con startingHealth=50, assert healthSlider.maxValue == 50 |
| EraHUDWidget | Muestra nombre/icono/color | Fire EraEvents.OnEraLoaded, assert texto + sprite + color |
| Survival null safety | Show sin sistema no lanza | Widget orphan sin _survivalSystem, Show() no exception |

SetUp de SurvivalHUDWidgetTests migra: `new GameObject("HealthSlider").AddComponent<Slider>()` en vez de `AddComponent<Text>()`. Se añade `SetSliders()` análogo a `SetTextComponents()`.

## Migration / Rollout

No migration de datos. Assets de iconos son aditivos. **Cuidado**: el prefab HUD en la escena Evolucion.unity perderá referencias a `_resourceText` y `_healthText`/`_hungerText`/`_moraleText` al cambiar los campos serializados. Las tasks deben incluir la reasignación manual en el prefab.

## Gemini Prompt

Incluir en el diseño como referencia para el usuario. Estilo unificado:

```
cartoon 2D game UI icon, soft semi-realistic cartoon style, vibrant but high contrast
colors suitable for colorblind players, clean lines, bold shapes, transparent background,
high detail, professional game art, bright friendly atmosphere --ar 1:1
```

Iconos individuales (generar separados): 1) Food: apple + wheat stalk, red/gold. 2) Wood: stacked logs, brown. 3) Stone: grey rocks, cool tones. 4) Gold: shiny coins, yellow. 5) Population: person silhouette + heart, teal/green. UI sprites: 6-8) Slider fill bars (red/orange/blue-green). 9) HUD panel bg. 10) Era icon circle frame.
