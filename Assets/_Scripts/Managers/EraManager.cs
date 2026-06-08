using System;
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
        public int CurrentEraIndex => _currentEraIndex;
        public IReadOnlyList<EraDefinition> Eras => _eras;
        public event Action<EraDefinition> OnEraLoaded;

        private void Start()
        {
            if (_eras.Count == 0)
            {
                Debug.LogWarning("[EraManager] No hay eras configuradas!");
                return;
            }

            // Si alguien ya cargó una era (ej: desde save), no sobreescribir
            if (!_eraLoaded)
            {
                LoadEra(_currentEraIndex);
            }
        }

        private bool _eraLoaded;

        /// <summary>
        /// Load era by index (used by save system).
        /// </summary>
        public void LoadEra(int index)
        {
            if (index < 0 || index >= _eras.Count) return;
            _currentEraIndex = index;
            _eraLoaded = true;
            DoLoadEra(_eras[index]);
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

        /// <summary>
        /// Load an era by its reference (used by ActionsPanel on advancement).
        /// Finds the matching era in the list and loads it.
        /// </summary>
        public void LoadEra(EraDefinition era)
        {
            var idx = _eras.IndexOf(era);
            if (idx >= 0)
                _currentEraIndex = idx;
            DoLoadEra(era);
        }

        private void DoLoadEra(EraDefinition era)
        {
            Debug.Log($"[Evolucion] Era: {era.eraName} — {era.description}");
            if (!string.IsNullOrEmpty(era.historicalFact))
                Debug.Log($"[Evolucion] Dato histórico: {era.historicalFact}");

            OnEraLoaded?.Invoke(era);
            EraEvents.NotifyEraLoaded(era);
        }
    }
}
