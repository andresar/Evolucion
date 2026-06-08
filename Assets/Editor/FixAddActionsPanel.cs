using Evolucion.Core;
using Evolucion.Systems.Economy;
using Evolucion.UI.HUD;
using UnityEditor;
using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// Adds the ActionsPanel (resource gathering buttons + era advance)
/// to the scene. Safe to re-run (destroys old first).
/// Evolucion > Add Actions Panel
/// </summary>
public class FixAddActionsPanel
{
    private const string PANEL_NAME = "ActionsPanel";
    private const string CANVAS_NAME = "Canvas";
    private const string POPUP_NAME = "AdvancePopup";

    [MenuItem("Evolucion/Add Actions Panel")]
    static void Add()
    {
        var canvas = GameObject.Find(CANVAS_NAME)?.transform;
        if (canvas == null) { Debug.LogError("Canvas not found"); return; }

        // Destroy old if re-running
        var old = canvas.Find(PANEL_NAME);
        if (old != null) Object.DestroyImmediate(old.gameObject);
        var oldPopup = canvas.Find(POPUP_NAME);
        if (oldPopup != null) Object.DestroyImmediate(oldPopup.gameObject);

        var economy = Object.FindAnyObjectByType<EconomySystem>();

        // ── Actions Panel ──
        var panel = CreateUIObject(PANEL_NAME, canvas);
        var pRt = panel.GetComponent<RectTransform>();
        pRt.anchorMin = new Vector2(0, 0);
        pRt.anchorMax = new Vector2(1, 0);
        pRt.pivot = new Vector2(0.5f, 0);
        pRt.anchoredPosition = new Vector2(0, 0);
        pRt.sizeDelta = new Vector2(0, 44);

        var bg = panel.AddComponent<Image>();
        bg.color = new Color(0.08f, 0.08f, 0.12f, 0.88f);
        bg.raycastTarget = false;

        var widget = panel.AddComponent<ActionsPanelWidget>();
        widget._economy = economy;

        // Era name label (left side)
        var eraLabel = CreateText(panel, "EraLabel", "EDAD CLÁSICA", 14, TextAnchor.MiddleLeft, new Color(0.7f, 0.7f, 0.8f));
        var elRt = eraLabel.GetComponent<RectTransform>();
        elRt.anchorMin = new Vector2(0, 0.5f);
        elRt.anchorMax = new Vector2(0, 0.5f);
        elRt.pivot = new Vector2(0, 0.5f);
        elRt.anchoredPosition = new Vector2(10, 0);
        elRt.sizeDelta = new Vector2(140, 24);
        widget._eraNameLabel = eraLabel.GetComponent<Text>();

        // ── Resource buttons ──
        var actions = new[] {
            ("GatherFoodBtn", "🌾 Cazar", ResourceType.Food, 3),
            ("ChopWoodBtn", "🪵 Talar", ResourceType.Wood, 2),
            ("MineStoneBtn", "⛏️ Minar", ResourceType.Stone, 1),
            ("SmeltGoldBtn", "⚒️ Fundir", ResourceType.Gold, 1),
        };

        float btnX = 155f;
        foreach (var (btnName, label, _, _) in actions)
        {
            var btn = CreateButton(panel, btnName, label, 120, 30);
            var bRt = btn.GetComponent<RectTransform>();
            bRt.anchorMin = new Vector2(0, 0.5f);
            bRt.anchorMax = new Vector2(0, 0.5f);
            bRt.pivot = new Vector2(0, 0.5f);
            bRt.anchoredPosition = new Vector2(btnX, 0);
            bRt.sizeDelta = new Vector2(120, 30);

            // Assign to matching field on widget
            var fieldName = "_" + char.ToLower(btnName[0]) + btnName.Substring(1);
            var field = typeof(ActionsPanelWidget).GetField(fieldName);
            if (field != null)
                field.SetValue(widget, btn.GetComponent<Button>());
            else
                Debug.LogWarning($"Field '{fieldName}' not found on ActionsPanelWidget");

            btnX += 128f;
        }

        // ── Advance button (right side) ──
        var advBtn = CreateButton(panel, "AdvanceBtn", "▶️ Avanzar", 130, 30);
        var abRt = advBtn.GetComponent<RectTransform>();
        abRt.anchorMin = new Vector2(1, 0.5f);
        abRt.anchorMax = new Vector2(1, 0.5f);
        abRt.pivot = new Vector2(1, 0.5f);
        abRt.anchoredPosition = new Vector2(-10, 0);
        abRt.sizeDelta = new Vector2(130, 30);
        var advBtnComp = advBtn.GetComponent<Button>();
        advBtnComp.interactable = false;
        var advColors = advBtnComp.colors;
        advColors.disabledColor = new Color(0.4f, 0.4f, 0.4f, 0.5f);
        advBtnComp.colors = advColors;
        widget._advanceBtn = advBtnComp;

        // Cost text below advance button
        var costTxt = CreateText(panel, "AdvanceCost", "🌾0/0  🪵0/0  ⛏️0/0  ⚜️0/0", 10, TextAnchor.MiddleRight, new Color(0.6f, 0.6f, 0.6f));
        var ctRt = costTxt.GetComponent<RectTransform>();
        ctRt.anchorMin = new Vector2(1, 0.5f);
        ctRt.anchorMax = new Vector2(1, 0.5f);
        ctRt.pivot = new Vector2(1, 0.5f);
        ctRt.anchoredPosition = new Vector2(-10, -16);
        ctRt.sizeDelta = new Vector2(300, 16);
        widget._advanceCostText = costTxt.GetComponent<Text>();

        // ── Popup (centered overlay, hidden) ──
        var popup = CreateUIObject(POPUP_NAME, canvas);
        popup.SetActive(false);
        widget._popupPanel = popup;

        // Dark background blocker
        var blocker = CreateUIObject("Blocker", popup.transform);
        var blRt = blocker.GetComponent<RectTransform>();
        blRt.anchorMin = Vector2.zero;
        blRt.anchorMax = Vector2.one;
        blRt.sizeDelta = Vector2.zero;
        var blImg = blocker.AddComponent<Image>();
        blImg.color = new Color(0, 0, 0, 0.7f);
        blImg.raycastTarget = true;

        // Popup content
        var content = CreateUIObject("Content", popup.transform);
        var coRt = content.GetComponent<RectTransform>();
        coRt.anchorMin = new Vector2(0.5f, 0.5f);
        coRt.anchorMax = new Vector2(0.5f, 0.5f);
        coRt.pivot = new Vector2(0.5f, 0.5f);
        coRt.anchoredPosition = Vector2.zero;
        coRt.sizeDelta = new Vector2(450, 400);

        // Content background
        var coBg = content.AddComponent<Image>();
        coBg.color = new Color(0.12f, 0.12f, 0.18f, 1f);
        coBg.raycastTarget = false;

        // Era icon
        var popupIcon = CreateImage(content, "PopupIcon", null);
        var piRt = popupIcon.GetComponent<RectTransform>();
        piRt.anchorMin = new Vector2(0.5f, 1);
        piRt.anchorMax = new Vector2(0.5f, 1);
        piRt.pivot = new Vector2(0.5f, 1);
        piRt.anchoredPosition = new Vector2(0, -24);
        piRt.sizeDelta = new Vector2(48, 48);
        widget._popupIcon = popupIcon.GetComponent<Image>();

        // Popup title
        var popupTitle = CreateText(content, "PopupTitle", "NUEVA ERA", 22, TextAnchor.MiddleCenter, Color.white);
        var ptRt = popupTitle.GetComponent<RectTransform>();
        ptRt.anchorMin = new Vector2(0.5f, 1);
        ptRt.anchorMax = new Vector2(0.5f, 1);
        ptRt.pivot = new Vector2(0.5f, 1);
        ptRt.anchoredPosition = new Vector2(0, -90);
        ptRt.sizeDelta = new Vector2(400, 32);
        popupTitle.GetComponent<Text>().fontStyle = FontStyle.Bold;
        widget._popupTitle = popupTitle.GetComponent<Text>();

        // Historical fact
        var fact = CreateText(content, "PopupFact",
            "Dato histórico interesante sobre esta era.",
            15, TextAnchor.MiddleCenter, new Color(0.85f, 0.85f, 0.9f));
        var faRt = fact.GetComponent<RectTransform>();
        faRt.anchorMin = new Vector2(0.5f, 0.5f);
        faRt.anchorMax = new Vector2(0.5f, 0.5f);
        faRt.pivot = new Vector2(0.5f, 0.5f);
        faRt.anchoredPosition = new Vector2(0, -10);
        faRt.sizeDelta = new Vector2(380, 100);
        var factText = fact.GetComponent<Text>();
        factText.alignment = TextAnchor.UpperCenter;
        widget._popupFact = factText;

        // Continue button
        var contBtn = CreateButton(content, "ContinueBtn", "▶️ Continuar", 180, 36);
        var cbRt = contBtn.GetComponent<RectTransform>();
        cbRt.anchorMin = new Vector2(0.5f, 0);
        cbRt.anchorMax = new Vector2(0.5f, 0);
        cbRt.pivot = new Vector2(0.5f, 0);
        cbRt.anchoredPosition = new Vector2(0, 24);
        cbRt.sizeDelta = new Vector2(180, 36);
        widget._popupContinueBtn = contBtn.GetComponent<Button>();

        Debug.Log("Actions Panel added! Save scene (Ctrl+S).");
    }

    // ── Helpers ──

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

    private static GameObject CreateButton(GameObject parent, string name, string label,
        float width, float height)
    {
        var go = CreateUIObject(name, parent.transform);
        var img = go.AddComponent<Image>();
        img.color = Color.clear;
        img.raycastTarget = true;
        var btn = go.AddComponent<Button>();
        btn.targetGraphic = img;
        btn.transition = Selectable.Transition.ColorTint;
        var colors = btn.colors;
        colors.normalColor = new Color(0.25f, 0.3f, 0.4f, 1f);
        colors.highlightedColor = new Color(0.3f, 0.35f, 0.45f, 1f);
        colors.pressedColor = new Color(0.15f, 0.2f, 0.3f, 1f);
        colors.selectedColor = new Color(0.25f, 0.3f, 0.4f, 1f);
        colors.disabledColor = new Color(0.15f, 0.15f, 0.2f, 0.4f);
        btn.colors = colors;

        var text = CreateUIObject("Text", go.transform);
        var tRt = text.GetComponent<RectTransform>();
        tRt.anchorMin = Vector2.zero;
        tRt.anchorMax = Vector2.one;
        tRt.offsetMin = Vector2.zero;
        tRt.offsetMax = Vector2.zero;
        var txt = text.AddComponent<Text>();
        txt.text = label;
        txt.fontSize = 12;
        txt.alignment = TextAnchor.MiddleCenter;
        txt.color = Color.white;
        txt.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
        txt.raycastTarget = false;

        return go;
    }
}
