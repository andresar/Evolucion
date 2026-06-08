using UnityEngine;
using UnityEngine.UI;
using UnityEditor;

/// <summary>
/// Fixes layout issues caused by the aggressive FixUILayout script.
/// Evolucion > Fix UI Revert
/// </summary>
public class FixUIRevert
{
    [MenuItem("Evolucion/Fix UI Revert")]
    static void Revert()
    {
        var canvas = GameObject.Find("Canvas")?.transform;
        if (canvas == null) { Debug.LogError("Canvas not found"); return; }

        // 1. Fix slider Fills — restore anchors from (0,0)-(0,0) to (0,0)-(1,1)
        var sliders = new[] { "HealthSlider", "HungerSlider", "MoraleSlider" };
        foreach (var s in sliders)
        {
            var fillPath = s + "/Fill Area/Fill";
            var fill = GameObject.Find(fillPath)?.transform;
            if (fill == null) { Debug.LogWarning("Fill not found: " + fillPath); continue; }
            var rt = fill.GetComponent<RectTransform>();
            if (rt == null) continue;
            rt.anchorMin = Vector2.zero;
            rt.anchorMax = Vector2.one;
            rt.offsetMin = Vector2.zero;
            rt.offsetMax = Vector2.zero;
            Debug.Log("Fixed Fill anchors for " + s);
        }

        // 2. Fix slider sizes: 350x32 instead of the old 200x24 AND properly positioned
        foreach (var s in sliders)
        {
            var slider = GameObject.Find(s)?.transform;
            if (slider == null) continue;
            var rt = slider.GetComponent<RectTransform>();
            if (rt == null) continue;
            rt.sizeDelta = new Vector2(350, 32);
        }

        // 3. Fix SurvivalHUD container — back to center but properly visible
        var survivalHUD = canvas.Find("SurvivalHUD");
        if (survivalHUD != null)
        {
            var rt = survivalHUD.GetComponent<RectTransform>();
            rt.anchorMin = new Vector2(0.5f, 0);
            rt.anchorMax = new Vector2(0.5f, 0);
            rt.pivot = new Vector2(0.5f, 0);
            rt.anchoredPosition = new Vector2(-200, 20);
            rt.sizeDelta = new Vector2(550, 200);
        }

        // 4. Reposition value texts next to sliders
        var stats = new[] { ("Health", 0f), ("Hunger", -50f), ("Morale", -100f) };
        foreach (var (stat, y) in stats)
        {
            var val = GameObject.Find(stat + "Value")?.transform;
            if (val != null)
            {
                var rt = val.GetComponent<RectTransform>();
                rt.anchorMin = new Vector2(0, 0.5f);
                rt.anchorMax = new Vector2(0, 0.5f);
                rt.pivot = new Vector2(0.5f, 0.5f);
                rt.anchoredPosition = new Vector2(370, y);
                rt.sizeDelta = new Vector2(60, 28);
            }
        }

        // 5. Fix ResourceHUD sibling order — move texts AFTER icons so they render on top
        var resourceHUD = canvas.Find("ResourceHUD");
        if (resourceHUD != null)
        {
            // Ensure ResourceText (food amount) renders AFTER FoodIcon
            var foodIcon = resourceHUD.Find("FoodIcon");
            var resourceText = resourceHUD.Find("ResourceText");
            if (foodIcon != null && resourceText != null)
            {
                resourceText.SetAsLastSibling();
                Debug.Log("Fixed ResourceHUD render order");
            }

            // Reposition all resource rows neatly: [Icon 32x32] [Text "000"]
            var rows = new[] { "Food", "Wood", "Stone", "Gold", "Population" };
            float yOff = 0;
            foreach (var type in rows)
            {
                var icon = resourceHUD.Find(type + "Icon");
                if (icon != null)
                {
                    var rt = icon.GetComponent<RectTransform>();
                    rt.anchorMin = new Vector2(0, 1);
                    rt.anchorMax = new Vector2(0, 1);
                    rt.pivot = new Vector2(0, 1);
                    rt.anchoredPosition = new Vector2(10, yOff - 32);
                    rt.sizeDelta = new Vector2(28, 28);
                }

                // Find text (may be "typeText" or "ResourceText" for food)
                var txt = resourceHUD.Find(type + "Text");
                if (txt == null && type == "Food") txt = resourceHUD.Find("ResourceText");
                if (txt != null)
                {
                    var rt = txt.GetComponent<RectTransform>();
                    rt.anchorMin = new Vector2(0, 1);
                    rt.anchorMax = new Vector2(0, 1);
                    rt.pivot = new Vector2(0, 1);
                    rt.anchoredPosition = new Vector2(42, yOff - 32);
                    rt.sizeDelta = new Vector2(60, 24);
                }
                yOff -= 40;
            }

            // Reorder: all texts after icons
            foreach (var type in rows)
            {
                var txt = resourceHUD.Find(type + "Text");
                if (txt != null) txt.SetAsLastSibling();
            }
            var resText = resourceHUD.Find("ResourceText");
            if (resText != null) resText.SetAsLastSibling();
        }

        // 6. Fix EraHUD — position properly
        var eraHUD = canvas.Find("EraHUD");
        if (eraHUD != null)
        {
            var rt = eraHUD.GetComponent<RectTransform>();
            rt.anchorMin = new Vector2(0.5f, 1);
            rt.anchorMax = new Vector2(0.5f, 1);
            rt.pivot = new Vector2(0.5f, 1);
            rt.anchoredPosition = new Vector2(0, -20);
            rt.sizeDelta = new Vector2(400, 60);

            var nameTxt = eraHUD.Find("EraNameText");
            if (nameTxt != null)
            {
                var nrt = nameTxt.GetComponent<RectTransform>();
                nrt.anchorMin = new Vector2(0.5f, 0.5f);
                nrt.anchorMax = new Vector2(0.5f, 0.5f);
                nrt.anchoredPosition = new Vector2(20, 0);
                nrt.sizeDelta = new Vector2(200, 32);
            }

            var icon = eraHUD.Find("EraIcon");
            if (icon != null)
            {
                var irt = icon.GetComponent<RectTransform>();
                irt.anchorMin = new Vector2(0.5f, 0.5f);
                irt.anchorMax = new Vector2(0.5f, 0.5f);
                irt.anchoredPosition = new Vector2(-100, 0);
                irt.sizeDelta = new Vector2(36, 36);
            }
        }

        Debug.Log("UI Reverted. Save scene (Ctrl+S).");
    }
}
