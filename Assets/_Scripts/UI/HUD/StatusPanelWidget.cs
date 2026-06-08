using Evolucion.Core;
using Evolucion.Systems.Survival;
using UnityEngine;
using UnityEngine.UI;

namespace Evolucion.UI.HUD
{
    /// <summary>
    /// Right-side status panel: "ESTADO" header + Health/Hunger/Morale bars
    /// with labels and percentage.
    /// Replaces SurvivalHUDWidget.
    /// </summary>
    public class StatusPanelWidget : BaseUIWidget
    {
        [Header("Sistema")]
        public BaseSystem _survivalSystem;

        [Header("Título")]
        public Text _titleText;

        [Header("Salud")]
        public Text _healthLabel;
        public Slider _healthSlider;
        public Text _healthPercent;

        [Header("Hambre")]
        public Text _hungerLabel;
        public Slider _hungerSlider;
        public Text _hungerPercent;

        [Header("Moral")]
        public Text _moraleLabel;
        public Slider _moraleSlider;
        public Text _moralePercent;

        private ISurvivalSystem _cached;

        private void Start()
        {
            if (_survivalSystem == null)
                _survivalSystem = FindAnyObjectByType<SurvivalSystem>(FindObjectsInactive.Include);
            ResolveReferences();
            Show();
        }

        private void ResolveReferences()
        {
            if (_titleText == null)
            {
                var go = transform.Find("TitleText");
                if (go != null) _titleText = go.GetComponent<Text>();
            }

            var statFields = new (string, string)[]
            {
                ("_healthLabel", "HealthLabel"),
                ("_healthSlider", "HealthSlider"),
                ("_healthPercent", "HealthPercent"),
                ("_hungerLabel", "HungerLabel"),
                ("_hungerSlider", "HungerSlider"),
                ("_hungerPercent", "HungerPercent"),
                ("_moraleLabel", "MoraleLabel"),
                ("_moraleSlider", "MoraleSlider"),
                ("_moralePercent", "MoralePercent"),
            };

            foreach (var (fieldName, childName) in statFields)
            {
                var fi = typeof(StatusPanelWidget).GetField(fieldName);
                if (fi == null) continue;
                var val = fi.GetValue(this);
                if (val != null) continue;

                var child = transform.Find(childName);
                if (child == null) continue;
                if (fieldName.Contains("Slider"))
                    fi.SetValue(this, child.GetComponent<Slider>());
                else
                    fi.SetValue(this, child.GetComponent<Text>());
            }
        }

        public void SetSystem(BaseSystem system)
        {
            _survivalSystem = system;
            _cached = system as ISurvivalSystem;
        }

        public override void Show()
        {
            if (_survivalSystem == null)
            {
                Debug.LogWarning("[StatusPanelWidget] No survival system assigned.");
                return;
            }

            _cached = _survivalSystem as ISurvivalSystem;
            if (_cached == null)
            {
                Debug.LogError("[StatusPanelWidget] Assigned system does not implement ISurvivalSystem.");
                return;
            }

            // Max values
            if (_healthSlider != null) _healthSlider.maxValue = _cached.MaxHealth;
            if (_hungerSlider != null) _hungerSlider.maxValue = _cached.MaxHunger;
            if (_moraleSlider != null) _moraleSlider.maxValue = 100;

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

            UpdateStat(_healthSlider, _healthPercent, _cached.Health, _cached.MaxHealth);
            UpdateStat(_hungerSlider, _hungerPercent, _cached.Hunger, _cached.MaxHunger);
            UpdateStat(_moraleSlider, _moralePercent, _cached.Morale, 100);
        }

        private void UpdateStat(Slider slider, Text percentText, int current, int max)
        {
            if (slider != null)
                slider.value = current;
            if (percentText != null && max > 0)
                percentText.text = Mathf.RoundToInt((float)current / max * 100f) + "%";
        }

        private void OnHealthChanged(int health)
        {
            if (_healthSlider != null) _healthSlider.value = health;
            if (_healthPercent != null && _cached != null)
                _healthPercent.text = Mathf.RoundToInt((float)health / _cached.MaxHealth * 100f) + "%";
        }

        private void OnHungerChanged(int hunger)
        {
            if (_hungerSlider != null) _hungerSlider.value = hunger;
            if (_hungerPercent != null && _cached != null)
                _hungerPercent.text = Mathf.RoundToInt((float)hunger / _cached.MaxHunger * 100f) + "%";
        }

        private void OnMoraleChanged(int morale)
        {
            if (_moraleSlider != null) _moraleSlider.value = morale;
            if (_moralePercent != null)
                _moralePercent.text = Mathf.RoundToInt((float)morale / 100f * 100f) + "%";
        }
    }
}
