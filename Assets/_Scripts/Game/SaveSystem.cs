using System;
using System.IO;
using Evolucion.Systems.Economy;
using Evolucion.Systems.Survival;
using UnityEngine;

namespace Evolucion.Core
{
    [Serializable]
    public class GameSaveData
    {
        public int eraIndex;
        public int food, wood, stone, gold, population;
        public int health, hunger, morale;
    }

    /// <summary>
    /// Guarda y carga la partida en Application.persistentDataPath/save.json
    /// </summary>
    public static class SaveSystem
    {
        private static string SavePath => Path.Combine(Application.persistentDataPath, "save.json");

        public static void Save(GameSaveData data)
        {
            try
            {
                var json = JsonUtility.ToJson(data, true);
                File.WriteAllText(SavePath, json);
                Debug.Log($"[Save] Partida guardada en {SavePath}");
            }
            catch (Exception ex)
            {
                Debug.LogError($"[Save] Error al guardar: {ex.Message}");
            }
        }

        public static GameSaveData Load()
        {
            try
            {
                if (!File.Exists(SavePath))
                {
                    Debug.Log("[Save] No hay partida guardada.");
                    return null;
                }
                var json = File.ReadAllText(SavePath);
                var data = JsonUtility.FromJson<GameSaveData>(json);
                Debug.Log($"[Save] Partida cargada desde {SavePath}");
                return data;
            }
            catch (Exception ex)
            {
                Debug.LogError($"[Save] Error al cargar: {ex.Message}");
                return null;
            }
        }

        public static void Delete()
        {
            if (File.Exists(SavePath))
            {
                File.Delete(SavePath);
                Debug.Log("[Save] Partida eliminada.");
            }
        }

        public static bool HasSave() => File.Exists(SavePath);

        /// <summary>
        /// Toma una foto del estado actual y devuelve un GameSaveData.
        /// </summary>
        public static GameSaveData Capture(EconomySystem ec, SurvivalSystem sv, int eraIndex)
        {
            var data = new GameSaveData();
            data.food = ec.GetAmount(ResourceType.Food);
            data.wood = ec.GetAmount(ResourceType.Wood);
            data.stone = ec.GetAmount(ResourceType.Stone);
            data.gold = ec.GetAmount(ResourceType.Gold);
            data.population = ec.GetAmount(ResourceType.Population);
            data.eraIndex = eraIndex;

            if (sv != null)
            {
                data.health = sv.Health;
                data.hunger = sv.Hunger;
                data.morale = sv.Morale;
            }

            return data;
        }
    }
}
