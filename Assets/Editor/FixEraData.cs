using Evolucion.Core;
using UnityEditor;
using UnityEngine;

/// <summary>
/// Completa los datos de las eras Medieval, Civilizaciones, Industrial
/// y arregla el encadenamiento (nextEra).
/// Evolucion > Fix Era Data
/// </summary>
public class FixEraData
{
    // GUIDs de cada era
    private const string PREHISTORIA = "47c88a19fcdc7d72db8996e3805346a8";
    private const string ANTIGUA = "8e8c6e9e14ead4dbe915b16bae863e4f";
    private const string MEDIEVAL = "00ea5236da4230d728715e7ee814a2fe";
    private const string CIVILIZACIONES = "b31e77a925cad71e494cc3165078712a";
    private const string INDUSTRIAL = "6316072a3d5c7c611bcb2e36f69254cc";

    [MenuItem("Evolucion/Fix Era Data")]
    static void Fix()
    {
        var antigua = AssetDatabase.LoadAssetAtPath<EraDefinition>(
            AssetDatabase.GUIDToAssetPath(ANTIGUA));
        var medieval = AssetDatabase.LoadAssetAtPath<EraDefinition>(
            AssetDatabase.GUIDToAssetPath(MEDIEVAL));
        var civilizaciones = AssetDatabase.LoadAssetAtPath<EraDefinition>(
            AssetDatabase.GUIDToAssetPath(CIVILIZACIONES));
        var industrial = AssetDatabase.LoadAssetAtPath<EraDefinition>(
            AssetDatabase.GUIDToAssetPath(INDUSTRIAL));

        // ── Actualizar Prehistoria (descripción más simple) ──
        var prehistoria = AssetDatabase.LoadAssetAtPath<EraDefinition>(
            AssetDatabase.GUIDToAssetPath(PREHISTORIA));
        var soPre = new SerializedObject(prehistoria);
        soPre.FindProperty("description").stringValue =
            "Los primeros humanos. Aprendieron a usar el fuego " +
            "y a hacer herramientas de piedra.";
        soPre.FindProperty("historicalFact").stringValue =
            "¿Sabías que antes los humanos vivían en cuevas " +
            "y pintaban animales en las paredes? Esas pinturas " +
            "todavía se pueden ver hoy.";
        soPre.ApplyModifiedProperties();

        // ── Arreglar cadena Antigua ──
        var soAntigua = new SerializedObject(antigua);
        soAntigua.FindProperty("nextEra").objectReferenceValue = medieval;
        soAntigua.FindProperty("eraIndex").intValue = 1;
        soAntigua.FindProperty("description").stringValue =
            "Las primeras ciudades grandes. Los egipcios construyeron " +
            "pirámides, los griegos inventaron la democracia.";
        soAntigua.FindProperty("historicalFact").stringValue =
            "¿Sabías que los egipcios construyeron las pirámides " +
            "sin máquinas ni grúas? Usaban rampas de tierra y " +
            "miles de personas empujando piedras enormes.";
        soAntigua.ApplyModifiedProperties();

        var soMedieval = new SerializedObject(medieval);
        soMedieval.FindProperty("nextEra").objectReferenceValue = civilizaciones;
        soMedieval.FindProperty("eraIndex").intValue = 2;
        soMedieval.FindProperty("eraName").stringValue = "Medieval";
        soMedieval.FindProperty("description").stringValue =
            "La época de los castillos y los caballeros con armaduras brillantes. " +
            "Los reyes gobernaban desde grandes castillos de piedra.";
        soMedieval.FindProperty("uiColor").colorValue = new Color(0.55f, 0.35f, 0.20f);
        soMedieval.FindProperty("startingPopulation").intValue = 20;
        soMedieval.FindProperty("startingFood").intValue = 20;
        soMedieval.FindProperty("startingWood").intValue = 15;
        soMedieval.FindProperty("startingStone").intValue = 15;
        soMedieval.FindProperty("startingGold").intValue = 10;
        soMedieval.FindProperty("startingHealth").intValue = 100;
        soMedieval.FindProperty("maxHunger").intValue = 120;
        soMedieval.FindProperty("foodConsumptionRate").intValue = 2;
        soMedieval.FindProperty("advanceFood").intValue = 150;
        soMedieval.FindProperty("advanceWood").intValue = 100;
        soMedieval.FindProperty("advanceStone").intValue = 80;
        soMedieval.FindProperty("advanceGold").intValue = 50;
        soMedieval.FindProperty("historicalFact").stringValue =
            "¿Sabías que los castillos tenían fosos con agua alrededor? " +
            "Servían para que los enemigos no pudieran acercarse a las murallas.";
        soMedieval.ApplyModifiedProperties();

        var soCivil = new SerializedObject(civilizaciones);
        soCivil.FindProperty("nextEra").objectReferenceValue = industrial;
        soCivil.FindProperty("eraIndex").intValue = 3;
        soCivil.FindProperty("eraName").stringValue = "Civilizaciones";
        soCivil.FindProperty("description").stringValue =
            "La gente empezó a explorar el mundo en grandes barcos. " +
            "Se inventaron la imprenta y los telescopios.";
        soCivil.FindProperty("uiColor").colorValue = new Color(0.2f, 0.4f, 0.7f);
        soCivil.FindProperty("startingPopulation").intValue = 40;
        soCivil.FindProperty("startingFood").intValue = 30;
        soCivil.FindProperty("startingWood").intValue = 20;
        soCivil.FindProperty("startingStone").intValue = 20;
        soCivil.FindProperty("startingGold").intValue = 15;
        soCivil.FindProperty("startingHealth").intValue = 100;
        soCivil.FindProperty("maxHunger").intValue = 140;
        soCivil.FindProperty("foodConsumptionRate").intValue = 3;
        soCivil.FindProperty("advanceFood").intValue = 300;
        soCivil.FindProperty("advanceWood").intValue = 200;
        soCivil.FindProperty("advanceStone").intValue = 150;
        soCivil.FindProperty("advanceGold").intValue = 100;
        soCivil.FindProperty("historicalFact").stringValue =
            "¿Sabías que los primeros libros se escribían a mano y " +
            "eran muy caros? La imprenta permitió hacer muchos libros " +
            "baratos para que todos pudieran aprender a leer.";
        soCivil.ApplyModifiedProperties();

        var soIndus = new SerializedObject(industrial);
        soIndus.FindProperty("nextEra").objectReferenceValue = null;
        soIndus.FindProperty("eraIndex").intValue = 4;
        soIndus.FindProperty("eraName").stringValue = "Industrial";
        soIndus.FindProperty("description").stringValue =
            "Aparecieron las máquinas y las fábricas. " +
            "La electricidad iluminó las ciudades y los trenes conectaron el mundo.";
        soIndus.FindProperty("uiColor").colorValue = new Color(0.7f, 0.3f, 0.1f);
        soIndus.FindProperty("startingPopulation").intValue = 80;
        soIndus.FindProperty("startingFood").intValue = 50;
        soIndus.FindProperty("startingWood").intValue = 30;
        soIndus.FindProperty("startingStone").intValue = 30;
        soIndus.FindProperty("startingGold").intValue = 25;
        soIndus.FindProperty("startingHealth").intValue = 100;
        soIndus.FindProperty("maxHunger").intValue = 160;
        soIndus.FindProperty("foodConsumptionRate").intValue = 4;
        soIndus.FindProperty("advanceFood").intValue = 350;
        soIndus.FindProperty("advanceWood").intValue = 200;
        soIndus.FindProperty("advanceStone").intValue = 150;
        soIndus.FindProperty("advanceGold").intValue = 100;
        soIndus.FindProperty("historicalFact").stringValue =
            "¿Sabías que antes de la electricidad la gente usaba velas " +
            "y lámparas de aceite para ver de noche? La bombilla de " +
            "Edison cambió todo eso para siempre.";
        soIndus.ApplyModifiedProperties();

        Debug.Log("Eras completadas y encadenadas correctamente!");
    }
}
