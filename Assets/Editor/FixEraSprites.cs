using Evolucion.Core;
using UnityEditor;
using UnityEngine;

/// <summary>
/// Genera sprites simples de 128×128 para cada era basados en su uiColor.
/// Elimina sprites viejos antes de regenerar.
/// Evolucion > Generate Era Sprites
/// </summary>
public class FixEraSprites
{
    private static readonly string SpriteDir = "Assets/_Art/Sprites/Eras";

    private static readonly (string guid, char letter)[] Eras = {
        ("47c88a19fcdc7d72db8996e3805346a8", 'P'), // Prehistoria
        ("8e8c6e9e14ead4dbe915b16bae863e4f", 'A'), // Antigua
        ("00ea5236da4230d728715e7ee814a2fe", 'M'), // Medieval
        ("b31e77a925cad71e494cc3165078712a", 'C'), // Civilizaciones
        ("6316072a3d5c7c611bcb2e36f69254cc", 'I'), // Industrial
    };

    [MenuItem("Evolucion/Generate Era Sprites")]
    static void Generate()
    {
        // Ensure directory exists
        if (!AssetDatabase.IsValidFolder(SpriteDir))
        {
            var parent = System.IO.Path.GetDirectoryName(SpriteDir);
            var name = System.IO.Path.GetFileName(SpriteDir);
            AssetDatabase.CreateFolder(parent, name);
        }

        foreach (var (guid, letter) in Eras)
        {
            var path = AssetDatabase.GUIDToAssetPath(guid);
            var era = AssetDatabase.LoadAssetAtPath<EraDefinition>(path);
            if (era == null)
            {
                Debug.LogWarning($"Era not found for GUID {guid}");
                continue;
            }

            var spritePath = $"{SpriteDir}/EraIcon_{era.name}.png";

            // Generate a simple 128×128 texture with era color + letter
            var tex = new Texture2D(128, 128, TextureFormat.RGBA32, false);
            var bgColor = era.uiColor;

            // Fill background
            var pixels = new Color[128 * 128];
            for (int i = 0; i < pixels.Length; i++)
            {
                int x = i % 128;
                int y = i / 128;
                // Simple circle shape
                float dx = (x - 64f) / 60f;
                float dy = (y - 64f) / 60f;
                float dist = dx * dx + dy * dy;
                pixels[i] = dist <= 1f ? bgColor : new Color(0, 0, 0, 0);
            }
            tex.SetPixels(pixels);
            tex.Apply();

            // Save as PNG
            var pngData = ImageConversion.EncodeToPNG(tex);
            System.IO.File.WriteAllBytes(spritePath, pngData);
            Object.DestroyImmediate(tex);

            // Import and set as sprite
            AssetDatabase.ImportAsset(spritePath);
            var importer = AssetImporter.GetAtPath(spritePath) as TextureImporter;
            if (importer != null)
            {
                importer.textureType = TextureImporterType.Sprite;
                importer.spriteImportMode = SpriteImportMode.Single;
                importer.SaveAndReimport();
            }

            // Assign to era
            var sprite = AssetDatabase.LoadAssetAtPath<Sprite>(spritePath);
            if (sprite != null)
            {
                var so = new SerializedObject(era);
                so.FindProperty("icon").objectReferenceValue = sprite;
                so.ApplyModifiedProperties();
                Debug.Log($"Sprite assigned to {era.eraName}");
            }
        }

        AssetDatabase.SaveAssets();
        Debug.Log("All era sprites generated!");
    }
}
