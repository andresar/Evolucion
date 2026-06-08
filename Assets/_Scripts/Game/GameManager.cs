using Evolucion.Core;
using Evolucion.Managers;
using Evolucion.Systems.Economy;
using Evolucion.Systems.Survival;
using UnityEngine;

namespace Evolucion.Core
{
    /// <summary>
    /// Punto de entrada del juego. Inicializa sistemas, carga/guarda partida.
    /// </summary>
    public class GameManager : MonoBehaviour
    {
        [Header("Config")]
        [SerializeField] private bool _debugMode = true;

        private IEconomySystem _economy;
        private ISurvivalSystem _survival;
        private EraManager _eraManager;

        private void Awake()
        {
            Application.targetFrameRate = 60;
            Application.wantsToQuit += OnWantsToQuit;
            DontDestroyOnLoad(gameObject);

            EraEvents.OnEraLoaded += OnEraLoaded;
        }

        private void Start()
        {
            FindSystems();
            TryLoadGame();
        }

        private void OnDestroy()
        {
            Application.wantsToQuit -= OnWantsToQuit;
            EraEvents.OnEraLoaded -= OnEraLoaded;
            AutoSave();
        }

        private void OnApplicationPause(bool pause)
        {
            if (pause) AutoSave();
        }

        private bool OnWantsToQuit()
        {
            AutoSave();
            return true;
        }

        private void FindSystems()
        {
            if (_economy == null)
                _economy = FindEconomySystem();
            if (_survival == null)
                _survival = FindSurvivalSystem();
            if (_eraManager == null)
                _eraManager = FindAnyObjectByType<EraManager>(FindObjectsInactive.Include);
        }

        private void TryLoadGame()
        {
            var data = SaveSystem.Load();
            if (data == null)
            {
                if (_debugMode)
                    Debug.Log("[Evolucion] Partida nueva — eras por defecto.");
                return;
            }

            if (_debugMode)
                Debug.Log($"[Evolucion] Partida cargada — era {data.eraIndex}");

            // Cargar era específica
            if (_eraManager != null && data.eraIndex >= 0)
                _eraManager.LoadEra(data.eraIndex);

            // Restaurar recursos (después de Init que los setea desde la era)
            if (_economy is EconomySystem ec && data.eraIndex >= 0)
            {
                ec.SetAmount(ResourceType.Food, data.food);
                ec.SetAmount(ResourceType.Wood, data.wood);
                ec.SetAmount(ResourceType.Stone, data.stone);
                ec.SetAmount(ResourceType.Gold, data.gold);
                ec.SetAmount(ResourceType.Population, data.population);
            }
        }

        public void AutoSave()
        {
            FindSystems();

            if (_economy is EconomySystem ec && _eraManager != null)
            {
                var sv = _survival as SurvivalSystem;
                var data = SaveSystem.Capture(ec, sv, _eraManager.CurrentEraIndex);
                SaveSystem.Save(data);
            }
        }

        private void OnEraLoaded(EraDefinition era)
        {
            FindSystems();

            _economy?.Init(era);

            if (_survival != null && _economy != null)
                _survival.Init(era, _economy);

            if (_debugMode)
                Debug.Log($"[Evolucion] Economy and Survival initialized for era: {era.eraName}");
        }

        private static IEconomySystem FindEconomySystem()
        {
            var objects = FindObjectsByType<MonoBehaviour>(FindObjectsInactive.Include);
            foreach (var obj in objects)
            {
                if (obj is IEconomySystem economy)
                    return economy;
            }
            return null;
        }

        private static ISurvivalSystem FindSurvivalSystem()
        {
            var objects = FindObjectsByType<MonoBehaviour>(FindObjectsInactive.Include);
            foreach (var obj in objects)
            {
                if (obj is ISurvivalSystem survival)
                    return survival;
            }
            return null;
        }
    }
}
