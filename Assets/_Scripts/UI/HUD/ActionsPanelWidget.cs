using Evolucion.Core;
using Evolucion.Managers;
using Evolucion.Systems.Economy;
using UnityEngine;
using UnityEngine.UI;



namespace Evolucion.UI.HUD
{
    /// <summary>
    /// Bottom action panel: resource gathering buttons + era advance + popup.
    /// </summary>
    public class ActionsPanelWidget : BaseUIWidget
    {
        // Public fields set by Editor script — avoid SerializedObject pitfalls
        public EconomySystem _economy;
        public Text _eraNameLabel;
        public Button _gatherFoodBtn;
        public Button _chopWoodBtn;
        public Button _mineStoneBtn;
        public Button _smeltGoldBtn;
        public Button _advanceBtn;
        public Text _advanceCostText;
        public GameObject _popupPanel;
        public Image _popupIcon;
        public Text _popupTitle;
        public Text _popupFact;
        public Button _popupContinueBtn;

        private IEconomySystem _cachedEconomy;
        private EraDefinition _currentEra;
        private bool _canAdvance;

        /// <summary>
        /// Asegura que el Button tenga un Graphic para recibir clicks.
        /// Si no tiene Image, le agrega uno transparente.
        /// </summary>
        private static void EnsureButtonGraphic(Button btn)
        {
            if (btn.targetGraphic != null && btn.targetGraphic.raycastTarget) return;
            var img = btn.GetComponent<Image>();
            if (img == null)
            {
                img = btn.gameObject.AddComponent<Image>();
                img.color = Color.clear;
            }
            img.raycastTarget = true;
            btn.targetGraphic = img;
        }

        private void Start()
        {
            if (_economy == null)
                _economy = FindAnyObjectByType<EconomySystem>(FindObjectsInactive.Include);
            ResolveReferences();
            EnsureAllButtonGraphics();
            Show();
        }

        private void EnsureAllButtonGraphics()
        {
            foreach (var field in new[] { "_gatherFoodBtn", "_chopWoodBtn", "_mineStoneBtn", "_smeltGoldBtn", "_advanceBtn", "_popupContinueBtn" })
            {
                var fi = typeof(ActionsPanelWidget).GetField(field);
                if (fi?.GetValue(this) is Button btn)
                    EnsureButtonGraphic(btn);
            }
        }

        private void ResolveReferences()
        {
            // Buttons (children of this panel)
            var btnNames = new[] { "GatherFoodBtn", "ChopWoodBtn", "MineStoneBtn", "SmeltGoldBtn", "AdvanceBtn" };
            foreach (var name in btnNames)
            {
                var fieldName = "_" + char.ToLower(name[0]) + name.Substring(1);
                var fi = typeof(ActionsPanelWidget).GetField(fieldName);
                if (fi == null) continue;
                if (fi.GetValue(this) != null) continue;

                var go = transform.Find(name);
                if (go == null) continue;
                var btn = go.GetComponent<Button>();
                if (btn == null) continue;
                EnsureButtonGraphic(btn);
                fi.SetValue(this, btn);
            }

            // Cost text
            if (_advanceCostText == null)
            {
                var go = transform.Find("AdvanceCost");
                if (go != null) _advanceCostText = go.GetComponent<Text>();
            }

            // Era label (editor creates "EraLabel")
            if (_eraNameLabel == null)
            {
                var go = transform.Find("EraLabel");
                if (go != null) _eraNameLabel = go.GetComponent<Text>();
            }

            // Popup — sibling under Canvas, creado inactivo
            if (_popupPanel == null && transform.parent != null)
            {
                var t = transform.parent.Find("AdvancePopup");
                if (t != null) _popupPanel = t.gameObject;
            }

            if (_popupPanel != null)
            {
                var content = _popupPanel.transform.Find("Content");
                if (content != null)
                {
                    if (_popupTitle == null)
                    {
                        var g = content.Find("PopupTitle");
                        if (g != null) _popupTitle = g.GetComponent<Text>();
                    }
                    if (_popupFact == null)
                    {
                        var g = content.Find("PopupFact");
                        if (g != null) _popupFact = g.GetComponent<Text>();
                    }
                    if (_popupContinueBtn == null)
                    {
                        var g = content.Find("ContinueBtn");
                        if (g != null)
                        {
                            var btn = g.GetComponent<Button>();
                            if (btn != null)
                            {
                                EnsureButtonGraphic(btn);
                                _popupContinueBtn = btn;
                            }
                        }
                    }
                    if (_popupIcon == null)
                    {
                        var g = content.Find("PopupIcon");
                        if (g != null) _popupIcon = g.GetComponent<Image>();
                    }
                }
            }
        }

        public override void Show()
        {
            base.Show();

            _cachedEconomy = _economy;

            // Wire resource buttons + sonidos
            if (_gatherFoodBtn != null)
            {
                _gatherFoodBtn.onClick.AddListener(() => { AudioHelper.PlayBeep(880f, 0.06f); _economy?.Add(ResourceType.Food, 3); });
            }
            if (_chopWoodBtn != null)
            {
                _chopWoodBtn.onClick.AddListener(() => { AudioHelper.PlayBeep(660f, 0.06f); _economy?.Add(ResourceType.Wood, 2); });
            }
            if (_mineStoneBtn != null)
            {
                _mineStoneBtn.onClick.AddListener(() => { AudioHelper.PlayBeep(440f, 0.08f); _economy?.Add(ResourceType.Stone, 1); });
            }
            if (_smeltGoldBtn != null)
            {
                _smeltGoldBtn.onClick.AddListener(() => { AudioHelper.PlayBeep(1100f, 0.05f); _economy?.Add(ResourceType.Gold, 1); });
            }

            // Wire advance
            if (_advanceBtn != null)
            {
                _advanceBtn.onClick.AddListener(TryAdvance);
                _advanceBtn.interactable = false;
            }

            // Wire popup continue
            if (_popupContinueBtn != null)
                _popupContinueBtn.onClick.AddListener(ConfirmAdvance);

            // Subscribe
            EraEvents.OnEraLoaded += OnEraLoaded;
            if (_economy != null)
                _economy.OnResourcesChanged += OnResourceChanged;

            if (_popupPanel != null)
                _popupPanel.SetActive(false);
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

        private void OnResourceChanged(ResourceType type, int delta)
        {
            Refresh();
        }

        public override void Refresh()
        {
            if (_currentEra == null || _cachedEconomy == null)
            {
                if (_advanceBtn != null) _advanceBtn.interactable = false;
                if (_advanceCostText != null)
                    _advanceCostText.text = "";
                return;
            }

            if (_eraNameLabel != null)
                _eraNameLabel.text = _currentEra.eraName;

            var next = _currentEra.nextEra;
            if (next == null)
            {
                if (_advanceBtn != null) _advanceBtn.interactable = false;
                if (_advanceCostText != null)
                    _advanceCostText.text = "ÚLTIMA ERA";
                return;
            }

            // Check advancement conditions
            _canAdvance = _cachedEconomy.GetAmount(ResourceType.Food) >= next.advanceFood
                       && _cachedEconomy.GetAmount(ResourceType.Wood) >= next.advanceWood
                       && _cachedEconomy.GetAmount(ResourceType.Stone) >= next.advanceStone
                       && _cachedEconomy.GetAmount(ResourceType.Gold) >= next.advanceGold;

            if (_advanceBtn != null) _advanceBtn.interactable = _canAdvance;

            if (_advanceCostText != null)
            {
                var food = _cachedEconomy.GetAmount(ResourceType.Food);
                var wood = _cachedEconomy.GetAmount(ResourceType.Wood);
                var stone = _cachedEconomy.GetAmount(ResourceType.Stone);
                var gold = _cachedEconomy.GetAmount(ResourceType.Gold);
                _advanceCostText.text = $"🌾{food}/{next.advanceFood}  🪵{wood}/{next.advanceWood}  " +
                                         $"⛏️{stone}/{next.advanceStone}  ⚜️{gold}/{next.advanceGold}";
            }
        }

        private void TryAdvance()
        {
            if (!_canAdvance || _currentEra?.nextEra == null) return;

            AudioHelper.PlayAdvanceSound();

            var next = _currentEra.nextEra;

            // Show popup
            _popupPanel.SetActive(true);
            if (_popupTitle != null)
                _popupTitle.text = next.eraName;
            if (_popupFact != null)
                _popupFact.text = next.historicalFact;
            if (_popupIcon != null)
            {
                if (next.icon != null)
                    _popupIcon.sprite = next.icon;
                _popupIcon.color = next.uiColor;
            }
        }

        private void ConfirmAdvance()
        {
            AudioHelper.PlayBeep(1320f, 0.15f);
            _popupPanel.SetActive(false);

            if (_currentEra?.nextEra == null) return;
            var next = _currentEra.nextEra;

            // Calculate surplus: keep resources beyond the advance cost
            var surplusFood = Mathf.Max(0, _cachedEconomy.GetAmount(ResourceType.Food) - next.advanceFood);
            var surplusWood = Mathf.Max(0, _cachedEconomy.GetAmount(ResourceType.Wood) - next.advanceWood);
            var surplusStone = Mathf.Max(0, _cachedEconomy.GetAmount(ResourceType.Stone) - next.advanceStone);
            var surplusGold = Mathf.Max(0, _cachedEconomy.GetAmount(ResourceType.Gold) - next.advanceGold);

            // Advance via EraManager to keep everything in sync
            var eraManager = Object.FindAnyObjectByType<EraManager>();
            if (eraManager != null)
                eraManager.LoadEra(next);
            else
                EraEvents.NotifyEraLoaded(next);  // fallback if no EraManager

            _currentEra = next;

            // Restore surplus after economy re-inits
            if (_economy != null)
            {
                _economy.Add(ResourceType.Food, surplusFood);
                _economy.Add(ResourceType.Wood, surplusWood);
                _economy.Add(ResourceType.Stone, surplusStone);
                _economy.Add(ResourceType.Gold, surplusGold);
            }

            _canAdvance = false;
            Refresh();
        }
    }
}
