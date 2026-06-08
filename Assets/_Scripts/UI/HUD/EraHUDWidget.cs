using Evolucion.Core;
using UnityEngine;
using UnityEngine.UI;

namespace Evolucion.UI.HUD
{
    /// <summary>
    /// HUD widget that displays the current era name, icon, and accent color.
    /// Subscribes to EraEvents.OnEraLoaded in Show() and unsubscribes in Hide().
    /// </summary>
    public class EraHUDWidget : BaseUIWidget
    {
        [SerializeField] private Text _eraNameText;
        [SerializeField] private Image _eraIcon;

        private EraDefinition _currentEra;

        private void Start() => Show();

        public override void Show()
        {
            base.Show();
            EraEvents.OnEraLoaded += OnEraLoaded;
            Refresh();
        }

        public override void Hide()
        {
            base.Hide();
            EraEvents.OnEraLoaded -= OnEraLoaded;
        }

        private void OnEraLoaded(EraDefinition era)
        {
            _currentEra = era;
            ApplyEra(era);
        }

        public override void Refresh()
        {
            if (_currentEra != null)
                ApplyEra(_currentEra);
        }

        private void ApplyEra(EraDefinition era)
        {
            if (era == null) return;

            if (_eraNameText != null)
            {
                _eraNameText.text = era.eraName;
                _eraNameText.color = era.uiColor;
            }

            if (_eraIcon != null)
            {
                if (era.icon != null)
                    _eraIcon.sprite = era.icon;
                _eraIcon.color = era.uiColor;
            }
        }
    }
}
