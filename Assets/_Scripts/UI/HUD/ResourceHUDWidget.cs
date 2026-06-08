using Evolucion.Core;
using Evolucion.Systems.Economy;
using UnityEngine;
using UnityEngine.UI;

namespace Evolucion.UI.HUD
{
    public class ResourceHUDWidget : BaseUIWidget
    {
        [Header("Recursos")]
        [SerializeField] private EconomySystem _economy;
        [SerializeField] private Text _foodAmount;
        [SerializeField] private Text _woodAmount;
        [SerializeField] private Text _stoneAmount;
        [SerializeField] private Text _goldAmount;
        [SerializeField] private Text _populationAmount;

        [Header("Opcional — íconos")]
        [SerializeField] private Image _foodIcon;
        [SerializeField] private Image _woodIcon;
        [SerializeField] private Image _stoneIcon;
        [SerializeField] private Image _goldIcon;
        [SerializeField] private Image _populationIcon;

        private void Start() => Show();

        public override void Show()
        {
            base.Show();
            if (_economy != null)
                _economy.OnResourcesChanged += OnResourceChanged;
            Refresh();
        }

        public override void Hide()
        {
            base.Hide();
            if (_economy != null)
                _economy.OnResourcesChanged -= OnResourceChanged;
        }

        private void OnResourceChanged(ResourceType type, int delta) => Refresh();

        public override void Refresh()
        {
            if (_economy == null) return;

            SetText(_foodAmount, ResourceType.Food);
            SetText(_woodAmount, ResourceType.Wood);
            SetText(_stoneAmount, ResourceType.Stone);
            SetText(_goldAmount, ResourceType.Gold);
            SetText(_populationAmount, ResourceType.Population);
        }

        private void SetText(Text text, ResourceType type)
        {
            if (text == null) return;
            text.text = _economy.GetAmount(type).ToString();
        }
    }
}
