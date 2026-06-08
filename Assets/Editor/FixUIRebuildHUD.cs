using Evolucion.Core;
using Evolucion.Systems.Economy;
using Evolucion.UI.HUD;
using UnityEditor;
using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// Rebuilds the HUD layout: TopBarWidget (left: era + progress, right: resources)
/// and StatusPanelWidget (right side: health/hunger/morale bars).
/// Deletes old EraHUD, ResourceHUD, and SurvivalHUD.
/// Evolucion > Rebuild HUD
/// </summary>
public class FixUIRebuildHUD
{
    private const string CANVAS_NAME = "Canvas";
    private const string TOP_BAR = "TopBarHUD";
    private const string STATUS_PANEL = "StatusPanel";

    [MenuItem("Evolucion/Rebuild HUD")]
    static void Rebuild()
    {
        var canvas = GameObject.Find(CANVAS_NAME)?.transform;
        if (canvas == null) { Debug.LogError("Canvas not found"); return; }

        // ── 1. Destroy OLD HUD objects ──
        DestroyOld(canvas, "EraHUD");
        DestroyOld(canvas, "ResourceHUD");
        DestroyOld(canvas, "SurvivalHUD");
        DestroyOld(canvas, TOP_BAR);
        DestroyOld(canvas, STATUS_PANEL);

        // ── 2. Find systems ──
        var economy = Object.FindAnyObjectByType<EconomySystem>();
        var allSystems = Object.FindObjectsByType<BaseSystem>(FindObjectsInactive.Include);
        BaseSystem survival = null;
        foreach (var s in allSystems)
            if (s is ISurvivalSystem) { survival = s; break; }

        // ── 3. Create TopBarHUD ──
        var topBar = CreateUIObject(TOP_BAR, canvas);
        var tbRt = topBar.GetComponent<RectTransform>();
        tbRt.anchorMin = new Vector2(0, 1);
        tbRt.anchorMax = new Vector2(1, 1);
        tbRt.pivot = new Vector2(0.5f, 1);
        tbRt.anchoredPosition = new Vector2(0, 0);
        tbRt.sizeDelta = new Vector2(0, 64);

        var barImg = topBar.AddComponent<Image>();
        barImg.color = new Color(0.08f, 0.08f, 0.12f, 0.92f);
        barImg.raycastTarget = false;

        var tw = topBar.AddComponent<TopBarWidget>();
        tw._economy = economy;

        // ── 3a. Era name text (left) ──
        var eraName = CreateText(topBar, "EraNameText", "EDAD CLÁSICA", 20, TextAnchor.MiddleLeft, Color.white);
        eraName.GetComponent<Text>().fontStyle = FontStyle.Bold;
        var eraRt = eraName.GetComponent<RectTransform>();
        eraRt.anchorMin = new Vector2(0, 0.5f);
        eraRt.anchorMax = new Vector2(0, 0.5f);
        eraRt.pivot = new Vector2(0, 0.5f);
        eraRt.anchoredPosition = new Vector2(14, 10);
        eraRt.sizeDelta = new Vector2(180, 28);
        tw._eraNameText = eraName.GetComponent<Text>();

        // ── 3b. Era progress bar ──
        var progressBar = CreateSlider(topBar, "EraProgressBar", 0f, 1f, 0f, false);
        var pbRt = progressBar.GetComponent<RectTransform>();
        pbRt.anchorMin = new Vector2(0, 0.5f);
        pbRt.anchorMax = new Vector2(0, 0.5f);
        pbRt.pivot = new Vector2(0, 0.5f);
        pbRt.anchoredPosition = new Vector2(14, -20);
        pbRt.sizeDelta = new Vector2(200, 10);
        tw._eraProgressBar = progressBar.GetComponent<Slider>();

        // ── 3c. Resource icons + texts (right side) ──
        var resourceTypes = new[] {
            ("Food", "FoodIcon", "FoodText"),
            ("Wood", "WoodIcon", "WoodText"),
            ("Stone", "StoneIcon", "StoneText"),
            ("Gold", "GoldIcon", "GoldText"),
            ("Population", "PopulationIcon", "PopulationText")
        };

        float startX = -20f;
        for (int i = resourceTypes.Length - 1; i >= 0; i--)
        {
            var (resName, iconName, textName) = resourceTypes[i];
            float groupWidth = (resName == "Population" ? 70f : 56f);
            float xOffset = startX - (resourceTypes.Length - 1 - i) * (groupWidth + 10f);

            // Icon
            var icon = CreateImage(topBar, iconName, LoadIconSprite(resName));
            var iRt = icon.GetComponent<RectTransform>();
            iRt.anchorMin = new Vector2(1, 0.5f);
            iRt.anchorMax = new Vector2(1, 0.5f);
            iRt.pivot = new Vector2(0, 0.5f);
            iRt.anchoredPosition = new Vector2(xOffset, 0);
            iRt.sizeDelta = new Vector2(20, 20);

            var iconField = "_" + char.ToLower(resName[0]) + resName.Substring(1) + "Icon";
            var fi = typeof(TopBarWidget).GetField(iconField);
            if (fi != null) fi.SetValue(tw, icon.GetComponent<Image>());

            // Amount text
            var txt = CreateText(topBar, textName, "0", 14, TextAnchor.MiddleLeft, Color.white);
            var tRt = txt.GetComponent<RectTransform>();
            tRt.anchorMin = new Vector2(1, 0.5f);
            tRt.anchorMax = new Vector2(1, 0.5f);
            tRt.pivot = new Vector2(0, 0.5f);
            tRt.anchoredPosition = new Vector2(xOffset + 24, 0);
            tRt.sizeDelta = new Vector2(groupWidth - 24, 20);

            var amtField = "_" + char.ToLower(resName[0]) + resName.Substring(1) + "Amount";
            if (resName == "Food") amtField = "_foodAmount";
            var fa = typeof(TopBarWidget).GetField(amtField);
            if (fa != null) fa.SetValue(tw, txt.GetComponent<Text>());
        }

        // ── 4. Create StatusPanel (right side) ──
        var statusPanel = CreateUIObject(STATUS_PANEL, canvas);
        var spRt = statusPanel.GetComponent<RectTransform>();
        spRt.anchorMin = new Vector2(1, 0.5f);
        spRt.anchorMax = new Vector2(1, 0.5f);
        spRt.pivot = new Vector2(1, 0.5f);
        spRt.anchoredPosition = new Vector2(-12, 20);
        spRt.sizeDelta = new Vector2(250, 260);

        var spImg = statusPanel.AddComponent<Image>();
        spImg.color = new Color(0.08f, 0.08f, 0.12f, 0.88f);
        spImg.raycastTarget = false;

        var sw = statusPanel.AddComponent<StatusPanelWidget>();
        sw._survivalSystem = survival;

        // Title
        var title = CreateText(statusPanel, "TitleText", "ESTADO", 16, TextAnchor.MiddleCenter, Color.white);
        var titleRt = title.GetComponent<RectTransform>();
        titleRt.anchorMin = new Vector2(0.5f, 1);
        titleRt.anchorMax = new Vector2(0.5f, 1);
        titleRt.pivot = new Vector2(0.5f, 1);
        titleRt.anchoredPosition = new Vector2(0, -16);
        titleRt.sizeDelta = new Vector2(230, 24);
        var t = title.GetComponent<Text>();
        t.fontStyle = FontStyle.Bold;
        sw._titleText = t;

        // Stat rows (sin emojis, más compactos)
        var stats = new[] {
            (statName: "Health", fieldPrefix: "health", label: "SALUD"),
            (statName: "Hunger", fieldPrefix: "hunger", label: "HAMBRE"),
            (statName: "Morale", fieldPrefix: "morale", label: "MORAL")
        };

        float yPos = -38f;
        foreach (var (statName, fieldPrefix, labelText) in stats)
        {
            var fillColor = statName switch
            {
                "Health" => new Color(0.3f, 0.8f, 0.5f, 1f),
                "Hunger" => new Color(1f, 0.6f, 0.2f, 1f),
                "Morale" => new Color(1f, 0.84f, 0f, 1f),
                _ => new Color(0.4f, 0.7f, 1f, 1f)
            };
            AssignStatRow(sw, statName, fieldPrefix, labelText, yPos, fillColor);
            yPos -= 44f;
        }

        Debug.Log("HUD rebuilt successfully! Save scene (Ctrl+S).");
    }

    private static void AssignStatRow(StatusPanelWidget sw, string statName, string fieldPrefix,
        string labelText, float yPos, Color fillColor)
    {
        // Label
        var label = CreateText(sw.gameObject, statName + "Label", labelText, 12, TextAnchor.MiddleLeft, Color.white);
        var lRt = label.GetComponent<RectTransform>();
        lRt.anchorMin = new Vector2(0, 0.5f);
        lRt.anchorMax = new Vector2(0, 0.5f);
        lRt.pivot = new Vector2(0, 0.5f);
        lRt.anchoredPosition = new Vector2(8, yPos);
        lRt.sizeDelta = new Vector2(90, 18);

        var lblField = typeof(StatusPanelWidget).GetField("_" + fieldPrefix + "Label");
        if (lblField != null) lblField.SetValue(sw, label.GetComponent<Text>());

        // Slider
        var sliderGo = CreateSlider(sw.gameObject, statName + "Slider", 0f, 100f, 50f, false);
        var fillArea = sliderGo.transform.Find("Fill Area");
        if (fillArea != null)
        {
            var fill = fillArea.Find("Fill");
            if (fill != null)
            {
                var fillImg = fill.GetComponent<Image>();
                if (fillImg != null) fillImg.color = fillColor;
            }
        }
        var sRt = sliderGo.GetComponent<RectTransform>();
        sRt.anchorMin = new Vector2(0, 0.5f);
        sRt.anchorMax = new Vector2(0, 0.5f);
        sRt.pivot = new Vector2(0, 0.5f);
        sRt.anchoredPosition = new Vector2(96, yPos);
        sRt.sizeDelta = new Vector2(100, 12);

        var sldField = typeof(StatusPanelWidget).GetField("_" + fieldPrefix + "Slider");
        if (sldField != null) sldField.SetValue(sw, sliderGo.GetComponent<Slider>());

        // Percentage text
        var pct = CreateText(sw.gameObject, statName + "Percent", "50%", 13, TextAnchor.MiddleLeft, Color.white);
        var pRt = pct.GetComponent<RectTransform>();
        pRt.anchorMin = new Vector2(0, 0.5f);
        pRt.anchorMax = new Vector2(0, 0.5f);
        pRt.pivot = new Vector2(0, 0.5f);
        pRt.anchoredPosition = new Vector2(200, yPos);
        pRt.sizeDelta = new Vector2(36, 18);

        var pctField = typeof(StatusPanelWidget).GetField("_" + fieldPrefix + "Percent");
        if (pctField != null) pctField.SetValue(sw, pct.GetComponent<Text>());
    }

    // ── UI Helpers ──

    private static GameObject CreateUIObject(string name, Transform parent)
    {
        var go = new GameObject(name, typeof(RectTransform));
        go.transform.SetParent(parent, false);
        return go;
    }

    private static GameObject CreateText(GameObject parent, string name, string content,
        int fontSize, TextAnchor align, Color color)
    {
        var go = CreateUIObject(name, parent.transform);
        var text = go.AddComponent<Text>();
        text.text = content;
        text.fontSize = fontSize;
        text.alignment = align;
        text.color = color;
        text.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
        text.raycastTarget = false;
        return go;
    }

    private static GameObject CreateImage(GameObject parent, string name, Sprite sprite)
    {
        var go = CreateUIObject(name, parent.transform);
        var img = go.AddComponent<Image>();
        if (sprite != null) img.sprite = sprite;
        img.raycastTarget = false;
        return go;
    }

    private static GameObject CreateSlider(GameObject parent, string name,
        float min, float max, float val, bool interactable)
    {
        var go = CreateUIObject(name, parent.transform);
        var slider = go.AddComponent<Slider>();
        slider.minValue = min;
        slider.maxValue = max;
        slider.value = val;
        slider.interactable = interactable;
        slider.transition = Selectable.Transition.None;

        var bgGo = CreateUIObject("Background", go.transform);
        var bgRt = bgGo.GetComponent<RectTransform>();
        bgRt.anchorMin = Vector2.zero;
        bgRt.anchorMax = Vector2.one;
        bgRt.offsetMin = Vector2.zero;
        bgRt.offsetMax = Vector2.zero;
        var bgImg = bgGo.AddComponent<Image>();
        bgImg.color = new Color(0.2f, 0.2f, 0.25f, 1f);
        bgImg.raycastTarget = false;
        slider.targetGraphic = bgImg;

        var fillAreaGo = CreateUIObject("Fill Area", go.transform);
        var faRt = fillAreaGo.GetComponent<RectTransform>();
        faRt.anchorMin = Vector2.zero;
        faRt.anchorMax = Vector2.one;
        faRt.offsetMin = new Vector2(2, 2);
        faRt.offsetMax = new Vector2(-2, -2);

        var fillGo = CreateUIObject("Fill", fillAreaGo.transform);
        var fillRt = fillGo.GetComponent<RectTransform>();
        fillRt.anchorMin = Vector2.zero;
        fillRt.anchorMax = Vector2.one;
        fillRt.offsetMin = Vector2.zero;
        fillRt.offsetMax = Vector2.zero;
        var fillImg = fillGo.AddComponent<Image>();
        fillImg.color = new Color(0.4f, 0.7f, 1f, 1f);
        fillImg.type = Image.Type.Sliced;
        fillImg.raycastTarget = false;
        slider.fillRect = fillRt;

        return go;
    }

    private static void DestroyOld(Transform parent, string name)
    {
        var old = parent.Find(name);
        if (old != null)
        {
            Object.DestroyImmediate(old.gameObject);
            Debug.Log($"Destroyed old {name}");
        }
    }

    private static Sprite LoadIconSprite(string name)
    {
        var filename = name.ToLowerInvariant() switch
        {
            "morale" => "moral",
            "health" => "health",
            "hunger" => "hunger",
            "food" => "food",
            "wood" => "wood",
            "stone" => "stone",
            "gold" => "gold",
            "population" => "population",
            _ => name.ToLowerInvariant()
        };
        var path = $"Assets/_Art/Sprites/Icons/{filename}.png";
        var sprite = AssetDatabase.LoadAssetAtPath<Sprite>(path);
        if (sprite != null) return sprite;
        Debug.LogWarning($"Icon sprite not found: {path}");
        return null;
    }
}
