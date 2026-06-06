using UnityEngine;

namespace Evolucion.Core
{
    /// <summary>
    /// Punto de entrada del juego. Inicializa sistemas y carga la primera era.
    /// </summary>
    public class GameManager : MonoBehaviour
    {
        [Header("Config")]
        [SerializeField] private bool _debugMode = true;

        private void Awake()
        {
            Application.targetFrameRate = 60;
            DontDestroyOnLoad(gameObject);
        }

        private void Start()
        {
            if (_debugMode)
                Debug.Log("[Evolucion] Juego iniciado correctamente — Bienvenido!");

            // TODO: Inicializar sistemas (EraManager, EconomyManager, etc.)
        }
    }
}
