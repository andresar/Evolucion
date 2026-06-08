using UnityEngine;

namespace Evolucion.Core
{
    /// <summary>
    /// Define los datos de una era histórica. Configurable desde el editor.
    /// </summary>
    [CreateAssetMenu(menuName = "Evolucion/Era", fileName = "Era_")]
    public class EraDefinition : ScriptableObject
    {
        [Header("Info")]
        public string eraName;
        [TextArea(3, 5)] public string description;
        public Sprite icon;
        public Color uiColor = Color.white;

        [Header("Progresión")]
        public int eraIndex;
        public EraDefinition nextEra;

        [Header("Gameplay")]
        public int startingPopulation;
        public int startingFood;
        public int startingGold;
        public int startingWood;
        public int startingStone;

        [Header("Avance de era")]
        public int advanceFood;
        public int advanceWood;
        public int advanceStone;
        public int advanceGold;

        [Header("Supervivencia")]
        public int startingHealth = 100;
        public int maxHunger = 100;
        public int foodConsumptionRate = 1;

        [Header("Educativo")]
        [TextArea(5, 10)] public string historicalFact;
        public Sprite historicalImage;
    }
}
