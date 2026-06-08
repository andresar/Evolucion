using System;
using System.Collections;
using Evolucion.Core;
using UnityEngine;

namespace Evolucion.Systems.Survival
{
    /// <summary>
    /// Gestiona la supervivencia de la población: hambre y salud.
    /// Consume Food del EconomySystem en cada Tick. Sin Food → Hunger++ → Health--.
    /// </summary>
    public class SurvivalSystem : BaseSystem, ISurvivalSystem
    {
        [SerializeField] private float _tickInterval = 1f;

        private IEconomySystem _economy;
        private int _startingHealth;
        private int _maxHunger;
        private int _foodConsumptionRate;
        private int _currentHealth;
        private int _currentHunger;
        private int _currentMorale;
        private Coroutine _tickCoroutine;

        public int Health => _currentHealth;
        public int Hunger => _currentHunger;
        public int Morale => _currentMorale;
        public int MaxHealth => _startingHealth;
        public int MaxHunger => _maxHunger;

        public event Action<int> OnHealthChanged;
        public event Action<int> OnHungerChanged;
        public event Action<int> OnMoraleChanged;

        // BaseSystem virtual — no-op; real init uses parameterised overload
        public override void Init() { }

        /// <summary>
        /// Initialise with era data and a reference to the economy system.
        /// Starts the autonomous Tick coroutine.
        /// </summary>
        public void Init(EraDefinition era, IEconomySystem economy)
        {
            if (era == null) throw new ArgumentNullException(nameof(era));
            if (economy == null) throw new ArgumentNullException(nameof(economy));

            _economy = economy;
            _startingHealth = Mathf.Max(1, era.startingHealth);
            _maxHunger = Mathf.Max(1, era.maxHunger);
            _foodConsumptionRate = Mathf.Max(1, era.foodConsumptionRate);
            _currentHealth = _startingHealth;
            _currentHunger = 0;
            _currentMorale = 100;

            StartTickLoop();
        }

        /// <summary>
        /// Single survival tick — called by the coroutine loop or manually.
        /// 1. Try to consume Food from economy.
        /// 2. If it fails → Hunger increases.
        /// 3. If Hunger ≥ max → Health decreases.
        /// 4. Clamp everything.
        /// 5. Fire events for changed stats.
        /// </summary>
        public override void Tick()
        {
            int prevHealth = _currentHealth;
            int prevHunger = _currentHunger;
            int prevMorale = _currentMorale;

            bool foodRemoved = _economy != null
                && _economy.Remove(ResourceType.Food, _foodConsumptionRate);

            if (!foodRemoved)
            {
                _currentHunger++;
            }

            if (_currentHunger >= _maxHunger)
            {
                _currentHealth--;
            }

            // Clamp to valid ranges
            _currentHealth = Mathf.Clamp(_currentHealth, 0, _startingHealth);
            _currentHunger = Mathf.Clamp(_currentHunger, 0, _maxHunger);
            // Morale unused for now — clamped defensively
            _currentMorale = Mathf.Clamp(_currentMorale, 0, 100);

            // Fire events only when the value actually changed
            if (_currentHealth != prevHealth)
                OnHealthChanged?.Invoke(_currentHealth);
            if (_currentHunger != prevHunger)
                OnHungerChanged?.Invoke(_currentHunger);
            if (_currentMorale != prevMorale)
                OnMoraleChanged?.Invoke(_currentMorale);
        }

        /// <summary>
        /// Stops the autonomous Tick coroutine.
        /// </summary>
        public override void Cleanup()
        {
            StopTickLoop();
        }

        // ── Coroutine lifecycle ──────────────────────────────────────

        private void StartTickLoop()
        {
            StopTickLoop(); // prevent double-start
            _tickCoroutine = StartCoroutine(TickLoop());
        }

        private void StopTickLoop()
        {
            if (_tickCoroutine != null)
            {
                StopCoroutine(_tickCoroutine);
                _tickCoroutine = null;
            }
        }

        private IEnumerator TickLoop()
        {
            while (true)
            {
                yield return new WaitForSeconds(_tickInterval);
                Tick();
            }
        }
    }
}
