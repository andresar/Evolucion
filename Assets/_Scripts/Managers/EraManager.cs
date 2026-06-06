using System.Collections.Generic;
using Evolucion.Core;
using UnityEngine;

namespace Evolucion.Managers
{
    /// <summary>
    /// Gestiona la progresión entre eras históricas.
    /// </summary>
    public class EraManager : MonoBehaviour
    {
        [Header("Eras")]
        [SerializeField] private List<EraDefinition> _eras = new();
        [SerializeField] private int _currentEraIndex = 0;

        public EraDefinition CurrentEra => _eras.Count > 0 ? _eras[_currentEraIndex] : null;

        private void Start()
        {
            if (_eras.Count == 0)
            {
                Debug.LogWarning("[EraManager] No hay eras configuradas!");
                return;
            }

            LoadEra(_currentEraIndex);
        }

        public void AdvanceEra()
        {
            if (_currentEraIndex >= _eras.Count - 1)
            {
                Debug.Log("[EraManager] Llegaste a la era final!");
                return;
            }

            _currentEraIndex++;
            LoadEra(_currentEraIndex);
        }

        private void LoadEra(int index)
        {
            var era = _eras[index];
            Debug.Log($"[Evolucion] Era {index + 1}: {era.eraName} — {era.description}");
            Debug.Log($"[Evolucion] Dato histórico: {era.historicalFact}");

            // TODO: Notificar a sistemas, actualizar UI, mostrar popup educativo
        }
    }
}
