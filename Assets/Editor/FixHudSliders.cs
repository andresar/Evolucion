using UnityEngine;
using UnityEngine.UI;
using UnityEditor;

/// <summary>
/// Fixes the SurvivalHUD scene objects: replaces old Text-only placeholders
/// with proper Unity Sliders and wires them to SurvivalHUDWidget.
/// Use: Evolucion > Fix HUD Sliders
/// </summary>
public class FixHudSliders : EditorWindow
{
    [MenuItem("Evolucion/Fix HUD Sliders")]
    static void Fix()
    {
        var hud = GameObject.Find("SurvivalHUD");
        if (hud == null) { Debug.LogError("SurvivalHUD not found in scene."); return; }

        // Find SurvivalHUDWidget without needing the type reference
        SerializedObject widget = null;
        foreach (var comp in hud.GetComponents(typeof(MonoBehaviour)))
        {
            var so = new SerializedObject(comp);
            var scriptProp = so.FindProperty("m_Script");
            if (scriptProp != null && scriptProp.objectReferenceValue != null
                && scriptProp.objectReferenceValue.name == "SurvivalHUDWidget")
            {
                widget = so;
                break;
            }
        }

        if (widget == null) { Debug.LogError("SurvivalHUDWidget component not found."); return; }

        // Fix each stat slider
        CreateSlider(hud.transform, widget, "HealthSlider", "HealthValue",
            "_healthSlider", "_healthValueText", -50f, new Color32(220, 50, 50, 255));
        CreateSlider(hud.transform, widget, "HungerSlider", "HungerValue",
            "_hungerSlider", "_hungerValueText", -100f, new Color32(220, 160, 40, 255));
        CreateSlider(hud.transform, widget, "MoraleSlider", "MoraleValue",
            "_moraleSlider", "_moraleValueText", -150f, new Color32(60, 160, 200, 255));

        widget.ApplyModifiedProperties();
        Debug.Log("HUD Sliders created and wired to SurvivalHUDWidget!");
    }

    static void CreateSlider(Transform parent, SerializedObject widget,
        string sliderName, string valueName,
        string sliderField, string valueTextField,
        float yPos, Color32 fillColor)
    {
        // Destroy old Text-only placeholder
        var oldChild = parent.Find(sliderName);
        if (oldChild != null)
            Object.DestroyImmediate(oldChild.gameObject);

        // --- Build proper Slider hierarchy ---

        // 1. Root Slider GameObject
        var sliderGo = new GameObject(sliderName, typeof(RectTransform));
        sliderGo.transform.SetParent(parent, false);
        var sliderRt = sliderGo.GetComponent<RectTransform>();
        sliderRt.anchorMin = new Vector2(0.5f, 0.5f);
        sliderRt.anchorMax = new Vector2(0.5f, 0.5f);
        sliderRt.sizeDelta = new Vector2(200, 24);
        sliderRt.anchoredPosition = new Vector2(-240f, yPos);

        // 2. Slider component
        var slider = sliderGo.AddComponent<Slider>();
        slider.interactable = false;
        slider.transition = Selectable.Transition.None;
        slider.minValue = 0;
        slider.maxValue = 100;
        slider.wholeNumbers = true;
        slider.value = 0;

        // 3. Background
        var bgGo = new GameObject("Background", typeof(RectTransform));
        bgGo.transform.SetParent(sliderGo.transform, false);
        var bgRt = bgGo.GetComponent<RectTransform>();
        bgRt.anchorMin = Vector2.zero;
        bgRt.anchorMax = Vector2.one;
        bgRt.offsetMin = Vector2.zero;
        bgRt.offsetMax = Vector2.zero;
        var bgImage = bgGo.AddComponent<Image>();
        bgImage.color = new Color32(40, 40, 40, 255);

        // 4. Fill Area
        var fillAreaGo = new GameObject("Fill Area", typeof(RectTransform));
        fillAreaGo.transform.SetParent(sliderGo.transform, false);
        var fillAreaRt = fillAreaGo.GetComponent<RectTransform>();
        fillAreaRt.anchorMin = Vector2.zero;
        fillAreaRt.anchorMax = Vector2.one;
        fillAreaRt.offsetMin = new Vector2(2, 2);
        fillAreaRt.offsetMax = new Vector2(-2, -2);

        // 5. Fill (the visual bar that shrinks/grows)
        var fillGo = new GameObject("Fill", typeof(RectTransform));
        fillGo.transform.SetParent(fillAreaGo.transform, false);
        var fillRt = fillGo.GetComponent<RectTransform>();
        fillRt.anchorMin = Vector2.zero;
        fillRt.anchorMax = Vector2.one;
        fillRt.offsetMin = Vector2.zero;
        fillRt.offsetMax = Vector2.zero;
        var fillImage = fillGo.AddComponent<Image>();
        fillImage.color = fillColor;
        fillImage.type = Image.Type.Filled;
        fillImage.fillMethod = Image.FillMethod.Horizontal;
        fillImage.fillOrigin = (int)Image.OriginHorizontal.Left;

        // Wire slider -> fillRect
        slider.fillRect = fillRt;
        slider.targetGraphic = fillImage;

        // Assign slider to widget serialized field
        widget.FindProperty(sliderField).objectReferenceValue = slider;

        // Reposition value text and assign it
        var valueGo = parent.Find(valueName);
        if (valueGo != null)
        {
            var valueRt = valueGo.GetComponent<RectTransform>();
            valueRt.anchoredPosition = new Vector2(-80f, yPos);

            var textComp = valueGo.GetComponent<Text>();
            widget.FindProperty(valueTextField).objectReferenceValue = textComp;
        }
    }
}
