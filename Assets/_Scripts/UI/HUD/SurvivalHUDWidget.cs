using Evolucion.Core;
using UnityEngine;
using UnityEngine.UI;

namespace Evolucion.UI.HUD
{
    /// <summary>
    /// HUD widget that displays survival stats (Health, Hunger, Morale)
    /// using Sliders + value labels.
    /// Subscribes to ISurvivalSystem events in Show() and unsubscribes in Hide().
    /// The target system is wired via Inspector as a BaseSystem reference,
    /// then cast to ISurvivalSystem at runtime.
    /// </summary>
    public class SurvivalHUDWidget : BaseUIWidget
    {
        [SerializeField] private BaseSystem _survivalSystem;
        [SerializeField] private Slider _healthSlider;
        [SerializeField] private Slider _hungerSlider;
        [SerializeField] private Slider _moraleSlider;
        [SerializeField] private Text _healthValueText;
        [SerializeField] private Text _hungerValueText;
        [SerializeField] private Text _moraleValueText;

        private ISurvivalSystem _cached;

        private void Start() => Show();

        /// <summary>
        /// Programmatic setter for tests or dynamic wiring.
        /// </summary>
        public void SetSystem(BaseSystem system)
        {
            _survivalSystem = system;
            _cached = system as ISurvivalSystem;
        }

        /// <summary>
        /// Programmatic setter for slider and value text injection (used by tests).
        /// </summary>
        public void SetSliders(Slider health, Slider hunger, Slider morale,
                               Text healthVal, Text hungerVal, Text moraleVal)
        {
            _healthSlider = health;
            _hungerSlider = hunger;
            _moraleSlider = morale;
            _healthValueText = healthVal;
            _hungerValueText = hungerVal;
            _moraleValueText = moraleVal;
        }

        public override void Show()
        {
            if (_survivalSystem == null)
            {
                Debug.LogWarning("[SurvivalHUDWidget] No survival system assigned.");
                return;
            }

            _cached = _survivalSystem as ISurvivalSystem;
            if (_cached == null)
            {
                Debug.LogError("[SurvivalHUDWidget] Assigned system does not implement ISurvivalSystem.");
                return;
            }

            // Configure slider max values from the survival system
            if (_healthSlider != null)
                _healthSlider.maxValue = _cached.MaxHealth;
            if (_hungerSlider != null)
                _hungerSlider.maxValue = _cached.MaxHunger;
            if (_moraleSlider != null)
                _moraleSlider.maxValue = 100;

            _cached.OnHealthChanged += OnHealthChanged;
            _cached.OnHungerChanged += OnHungerChanged;
            _cached.OnMoraleChanged += OnMoraleChanged;

            base.Show();
            Refresh();
        }

        public override void Hide()
        {
            base.Hide();

            if (_cached != null)
            {
                _cached.OnHealthChanged -= OnHealthChanged;
                _cached.OnHungerChanged -= OnHungerChanged;
                _cached.OnMoraleChanged -= OnMoraleChanged;
            }
        }

        public override void Refresh()
        {
            if (_cached == null) return;

            if (_healthSlider != null)
                _healthSlider.value = _cached.Health;
            if (_healthValueText != null)
                _healthValueText.text = _cached.Health.ToString();

            if (_hungerSlider != null)
                _hungerSlider.value = _cached.Hunger;
            if (_hungerValueText != null)
                _hungerValueText.text = _cached.Hunger.ToString();

            if (_moraleSlider != null)
                _moraleSlider.value = _cached.Morale;
            if (_moraleValueText != null)
                _moraleValueText.text = _cached.Morale.ToString();
        }

        private void OnHealthChanged(int health)
        {
            if (_healthSlider != null)
                _healthSlider.value = health;
            if (_healthValueText != null)
                _healthValueText.text = health.ToString();
        }

        private void OnHungerChanged(int hunger)
        {
            if (_hungerSlider != null)
                _hungerSlider.value = hunger;
            if (_hungerValueText != null)
                _hungerValueText.text = hunger.ToString();
        }

        private void OnMoraleChanged(int morale)
        {
            if (_moraleSlider != null)
                _moraleSlider.value = morale;
            if (_moraleValueText != null)
                _moraleValueText.text = morale.ToString();
        }
    }
}
