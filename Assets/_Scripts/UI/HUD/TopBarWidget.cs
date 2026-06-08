using Evolucion.Core;
using Evolucion.Systems.Economy;
using UnityEngine;
using UnityEngine.UI;

namespace Evolucion.UI.HUD
{
    /// <summary>
    /// Top bar HUD: era name + progress bar (0% fijo) on the left,
    /// resource icons + amounts on the right.
    /// Replaces EraHUDWidget + ResourceHUDWidget.
    /// </summary>
    public class TopBarWidget : BaseUIWidget
    {
        [Header("Era")]
        public Text _eraNameText;
        public Slider _eraProgressBar;

        [Header("Economía")]
        public EconomySystem _economy;

        [Header("Recursos — Textos")]
        public Text _foodAmount;
        public Text _woodAmount;
        public Text _stoneAmount;
        public Text _goldAmount;
        public Text _populationAmount;

        [Header("Recursos — Íconos")]
        public Image _foodIcon;
        public Image _woodIcon;
        public Image _stoneIcon;
        public Image _goldIcon;
        public Image _populationIcon;

        private EraDefinition _currentEra;

        private void Start()
        {
            if (_economy == null)
                _economy = FindAnyObjectByType<EconomySystem>(FindObjectsInactive.Include);
            ResolveReferences();
            Show();
        }

        private void ResolveReferences()
        {
            if (_eraNameText == null)
            {
                var go = transform.Find("EraNameText");
                if (go != null) _eraNameText = go.GetComponent<Text>();
            }
            if (_eraProgressBar == null)
            {
                var go = transform.Find("EraProgressBar");
                if (go != null) _eraProgressBar = go.GetComponent<Slider>();
            }

            var resourceFields = new (string, string)[]
            {
                ("_foodAmount", "FoodText"),
                ("_woodAmount", "WoodText"),
                ("_stoneAmount", "StoneText"),
                ("_goldAmount", "GoldText"),
                ("_populationAmount", "PopulationText"),
                ("_foodIcon", "FoodIcon"),
                ("_woodIcon", "WoodIcon"),
                ("_stoneIcon", "StoneIcon"),
                ("_goldIcon", "GoldIcon"),
                ("_populationIcon", "PopulationIcon"),
            };

            foreach (var (fieldName, childName) in resourceFields)
            {
                var fi = typeof(TopBarWidget).GetField(fieldName);
                if (fi == null) continue;
                var val = fi.GetValue(this);
                if (val != null) continue;

                var child = transform.Find(childName);
                if (child == null) continue;
                if (fieldName.EndsWith("Icon"))
                    fi.SetValue(this, child.GetComponent<Image>());
                else
                    fi.SetValue(this, child.GetComponent<Text>());
            }
        }

        public override void Show()
        {
            base.Show();
            EraEvents.OnEraLoaded += OnEraLoaded;
            if (_economy != null)
                _economy.OnResourcesChanged += OnResourceChanged;
            Refresh();
        }

        public override void Hide()
        {
            base.Hide();
            EraEvents.OnEraLoaded -= OnEraLoaded;
            if (_economy != null)
                _economy.OnResourcesChanged -= OnResourceChanged;
        }

        private void OnEraLoaded(EraDefinition era)
        {
            _currentEra = era;
            Refresh();
        }

        private void OnResourceChanged(ResourceType type, int delta) => Refresh();

        public override void Refresh()
        {
            if (_currentEra != null)
            {
                if (_eraNameText != null)
                    _eraNameText.text = _currentEra.eraName;
            }

            UpdateProgressBar();

            if (_economy == null) return;

            SetResourceText(_foodAmount, ResourceType.Food);
            SetResourceText(_woodAmount, ResourceType.Wood);
            SetResourceText(_stoneAmount, ResourceType.Stone);
            SetResourceText(_goldAmount, ResourceType.Gold);
            SetResourceText(_populationAmount, ResourceType.Population);
        }

        private void UpdateProgressBar()
        {
            if (_eraProgressBar == null || _economy == null || _currentEra == null) return;

            var next = _currentEra.nextEra;
            if (next == null)
            {
                _eraProgressBar.value = 1f; // última era, barra llena
                return;
            }

            // Progreso = promedio del % completado de cada recurso
            int[] current = {
                _economy.GetAmount(ResourceType.Food),
                _economy.GetAmount(ResourceType.Wood),
                _economy.GetAmount(ResourceType.Stone),
                _economy.GetAmount(ResourceType.Gold)
            };
            int[] required = {
                next.advanceFood,
                next.advanceWood,
                next.advanceStone,
                next.advanceGold
            };

            float total = 0f;
            for (int i = 0; i < 4; i++)
            {
                total += Mathf.Clamp01((float)current[i] / Mathf.Max(1, required[i]));
            }
            _eraProgressBar.value = total / 4f;
        }

        private void SetResourceText(Text text, ResourceType type)
        {
            if (text == null) return;
            text.text = _economy.GetAmount(type).ToString();
        }
    }
}
