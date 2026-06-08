using UnityEngine;
using UnityEngine.UI;
using UnityEditor;

/// <summary>
/// One-click UI layout + sprite + wiring fix.
/// Evolucion > Fix UI Layout
/// </summary>
public class FixUILayout
{
    static readonly string IconDir = "Assets/_Art/Sprites/Icons";

    [MenuItem("Evolucion/Fix UI Layout")]
    static void Fix()
    {
        // 1. Fix PNG imports to Sprite Single
        FixTextureImports();
        AssetDatabase.Refresh();

        var canvas = GameObject.Find("Canvas")?.transform;
        if (canvas == null) { Debug.LogError("Canvas not found"); return; }

        // 2. Layout all HUD sections
        LayoutEra(canvas);
        LayoutResources(canvas);
        LayoutSurvival(canvas);

        // 3. Assign sprites to all Image components
        AssignAllSprites();

        // 4. Wire serialized fields on widgets
        WireAllWidgetFields();

        Debug.Log("UI Layout fixed! Save scene (Ctrl+S).");
    }

    // ============================================================
    // TEXTURE IMPORT
    // ============================================================
    static void FixTextureImports()
    {
        var guids = AssetDatabase.FindAssets("t:Texture2D", new[] { IconDir });
        foreach (var guid in guids)
        {
            var path = AssetDatabase.GUIDToAssetPath(guid);
            var imp = AssetImporter.GetAtPath(path) as TextureImporter;
            if (imp == null) continue;
            if (imp.textureType == TextureImporterType.Sprite && imp.spriteImportMode == SpriteImportMode.Single)
                continue;
            imp.textureType = TextureImporterType.Sprite;
            imp.spriteImportMode = SpriteImportMode.Single;
            imp.SaveAndReimport();
            Debug.Log("Fixed import: " + path);
        }
    }

    // ============================================================
    // ERA HUD — top center
    // ============================================================
    static void LayoutEra(Transform canvas)
    {
        var hud = canvas.Find("EraHUD");
        if (hud == null) return;
        Rect(hud, 0.5f, 1, 0.5f, 1, new Vector2(0, -40), new Vector2(400, 60));

        // EraNameText — centered
        var nameT = hud.Find("EraNameText");
        if (nameT != null)
        {
            Rect(nameT, 0.5f, 0.5f, 0.5f, 0.5f, Vector2.zero, new Vector2(200, 36));
            var txt = nameT.GetComponent<Text>();
            if (txt != null) { txt.fontSize = 30; txt.alignment = TextAnchor.MiddleCenter; }
        }

        // EraIcon — left of text
        var icon = GetOrCreate(hud, "EraIcon", typeof(RectTransform), typeof(Image));
        Rect(icon.transform, 0.5f, 0.5f, 0.5f, 0.5f, new Vector2(-120, 0), new Vector2(40, 40));
    }

    // ============================================================
    // RESOURCE HUD — top-right
    // ============================================================
    static void LayoutResources(Transform canvas)
    {
        var hud = canvas.Find("ResourceHUD");
        if (hud == null) return;
        Rect(hud, 1, 1, 1, 1, new Vector2(-160, -40), new Vector2(200, 220));

        // Reparent legacy direct-canvas children to ResourceHUD
        ReparentTo(canvas, hud, "ResourceText");   // food amount
        ReparentTo(canvas, hud, "FoodText");
        ReparentTo(canvas, hud, "WoodText");
        ReparentTo(canvas, hud, "StoneText");
        ReparentTo(canvas, hud, "GoldText");
        ReparentTo(canvas, hud, "PopulationText");
        ReparentTo(canvas, hud, "FoodIcon");
        ReparentTo(canvas, hud, "WoodIcon");
        ReparentTo(canvas, hud, "StoneIcon");
        ReparentTo(canvas, hud, "GoldIcon");
        ReparentTo(canvas, hud, "PopulationIcon");

        // Layout rows
        var rows = new (string type, float y)[]
        {
            ("Food", 0f), ("Wood", -40f), ("Stone", -80f),
            ("Gold", -120f), ("Population", -160f)
        };

        foreach (var (type, y) in rows)
        {
            // Icon
            var iconObj = hud.Find(type + "Icon");
            if (iconObj != null)
                Rect(iconObj, 0.5f, 0.5f, 0.5f, 0.5f, new Vector2(-70, y), new Vector2(32, 32));

            // Text
            var txtObj = hud.Find(type + "Text");
            if (txtObj == null && type == "Food")
                txtObj = hud.Find("ResourceText");
            if (txtObj != null)
            {
                Rect(txtObj, 0.5f, 0.5f, 0.5f, 0.5f, new Vector2(-30, y), new Vector2(80, 28));
                var txt = txtObj.GetComponent<Text>();
                if (txt != null) { txt.fontSize = 20; txt.alignment = TextAnchor.MiddleLeft; }
            }
        }
    }

    // ============================================================
    // SURVIVAL HUD — bottom-left, bigger sliders
    // ============================================================
    static void LayoutSurvival(Transform canvas)
    {
        var hud = canvas.Find("SurvivalHUD");
        if (hud == null) return;
        Rect(hud, 0, 0, 0, 0.5f, new Vector2(20, 30), new Vector2(550, 180));

        var stats = new (string stat, float y)[] { ("Health", 0f), ("Hunger", -55f), ("Morale", -110f) };
        foreach (var (stat, y) in stats)
        {
            var slider = hud.Find(stat + "Slider");
            if (slider != null)
                Rect(slider, 0, 0.5f, 0, 0.5f, new Vector2(0, y), new Vector2(400, 32));

            var value = hud.Find(stat + "Value");
            if (value != null)
            {
                Rect(value, 0, 0.5f, 0, 0.5f, new Vector2(420, y), new Vector2(60, 28));
                var txt = value.GetComponent<Text>();
                if (txt != null) { txt.fontSize = 20; txt.alignment = TextAnchor.MiddleLeft; }
            }
        }
    }

    // ============================================================
    // SPRITE ASSIGNMENT
    // ============================================================
    static void AssignAllSprites()
    {
        AssignImage("EraHUD/EraIcon", "moral.png", 40, 40);
        AssignImage("ResourceHUD/FoodIcon", "food.png", 32, 32);
        AssignImage("ResourceHUD/WoodIcon", "wood.png", 32, 32);
        AssignImage("ResourceHUD/StoneIcon", "stone.png", 32, 32);
        AssignImage("ResourceHUD/GoldIcon", "gold.png", 32, 32);
        AssignImage("ResourceHUD/PopulationIcon", "population.png", 32, 32);
        AssignSliderFill("HealthSlider", "health.png");
        AssignSliderFill("HungerSlider", "hunger.png");
        AssignSliderFill("MoraleSlider", "moral.png");
    }

    static void AssignImage(string objPath, string pngName, float w, float h)
    {
        var go = GameObject.Find(objPath);
        if (go == null) { Debug.LogWarning("Not found: " + objPath); return; }
        var img = go.GetComponent<Image>();
        if (img == null) { go.AddComponent<Image>(); img = go.GetComponent<Image>(); }

        var sprite = LoadSprite(pngName);
        if (sprite == null) return;

        img.sprite = sprite;
        img.color = Color.white;
        img.type = Image.Type.Simple;
        EditorUtility.SetDirty(img);

        var rt = go.GetComponent<RectTransform>();
        if (rt != null) rt.sizeDelta = new Vector2(w, h);
    }

    static void AssignSliderFill(string sliderName, string pngName)
    {
        var go = GameObject.Find(sliderName + "/Fill Area/Fill");
        if (go == null) { Debug.LogWarning("Fill not found: " + sliderName); return; }
        var img = go.GetComponent<Image>();
        if (img == null) return;

        var sprite = LoadSprite(pngName);
        if (sprite == null) return;

        img.sprite = sprite;
        img.type = Image.Type.Filled;
        img.fillMethod = Image.FillMethod.Horizontal;
        img.fillOrigin = (int)Image.OriginHorizontal.Left;
        img.color = Color.white;
        EditorUtility.SetDirty(img);
    }

    static Sprite LoadSprite(string pngName)
    {
        var path = IconDir + "/" + pngName;
        var sprite = AssetDatabase.LoadAssetAtPath<Sprite>(path);
        if (sprite == null) Debug.LogWarning("Missing sprite: " + path);
        return sprite;
    }

    // ============================================================
    // WIDGET FIELD WIRING (SerializedObject)
    // ============================================================
    static void WireAllWidgetFields()
    {
        // Find ResourceHUDWidget
        WireWidgetFields("ResourceHUDWidget", (mb, so) =>
        {
            var types = new[] { "Food", "Wood", "Stone", "Gold", "Population" };
            foreach (var type in types)
            {
                var field = "_" + type.ToLower()[0] + type.Substring(1) + "Icon";
                var prop = so.FindProperty(field);
                if (prop == null || prop.objectReferenceValue != null) continue;

                var icon = mb.transform.Find(type + "Icon");
                if (icon == null) continue;
                var img = icon.GetComponent<Image>();
                if (img == null) continue;
                prop.objectReferenceValue = img;
            }
        });

        // Find EraHUDWidget
        WireWidgetFields("EraHUDWidget", (mb, so) =>
        {
            var prop = so.FindProperty("_eraIcon");
            if (prop == null || prop.objectReferenceValue != null) return;
            var icon = mb.transform.Find("EraIcon");
            if (icon == null) return;
            var img = icon.GetComponent<Image>();
            if (img == null) return;
            prop.objectReferenceValue = img;
        });
    }

    static void WireWidgetFields(string widgetName, System.Action<MonoBehaviour, SerializedObject> wire)
    {
        // Iterate using the generic type for type safety
        var all = Object.FindObjectsByType<MonoBehaviour>(FindObjectsInactive.Include);
        foreach (Object obj in all)
        {
            var mb = obj as MonoBehaviour;
            if (mb == null) continue;
            var so = new SerializedObject(obj);
            var script = so.FindProperty("m_Script");
            if (script?.objectReferenceValue?.name != widgetName) continue;
            wire(mb, so);
            so.ApplyModifiedProperties();
            EditorUtility.SetDirty(mb);
            Debug.Log("Wired fields for " + widgetName);
            break;
        }
    }

    // ============================================================
    // HELPERS
    // ============================================================
    static void Rect(Transform t, float axMin, float ayMin, float axMax, float ayMax,
        Vector2 pos, Vector2 size)
    {
        var rt = t.GetComponent<RectTransform>();
        if (rt == null) return;
        rt.anchorMin = new Vector2(axMin, ayMin);
        rt.anchorMax = new Vector2(axMax, ayMax);
        rt.pivot = new Vector2(0.5f, 0.5f);
        rt.anchoredPosition = pos;
        rt.sizeDelta = size;
    }

    static GameObject GetOrCreate(Transform parent, string name, params System.Type[] components)
    {
        var t = parent.Find(name);
        if (t != null) return t.gameObject;
        var go = new GameObject(name, components);
        go.transform.SetParent(parent, false);
        return go;
    }

    static void ReparentTo(Transform fromParent, Transform toParent, string childName)
    {
        var t = fromParent.Find(childName);
        if (t == null) return;
        // Only reparent if currently under fromParent
        if (t.parent == toParent) return;
        t.SetParent(toParent, false);
        Debug.Log($"Reparented {childName} -> {toParent.name}");
    }
}
