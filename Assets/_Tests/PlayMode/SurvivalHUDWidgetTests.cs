using System;
using System.Collections;
using Evolucion.Core;
using Evolucion.Systems.Survival;
using Evolucion.UI.HUD;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;
using UnityEngine.UI;

namespace Evolucion.Tests.PlayMode
{
    public class SurvivalHUDWidgetTests
    {
        private GameObject _root;
        private SurvivalHUDWidget _widget;
        private SurvivalSystem _system;
        private MockEconomy _economy;
        private EraDefinition _era;

        private Slider _healthSlider;
        private Slider _hungerSlider;
        private Slider _moraleSlider;
        private Text _healthValueText;
        private Text _hungerValueText;
        private Text _moraleValueText;

        [SetUp]
        public void SetUp()
        {
            _root = new GameObject("Root");
            _root.AddComponent<Canvas>();

            // Widget
            var widgetGo = new GameObject("SurvivalHUDWidget");
            widgetGo.transform.SetParent(_root.transform);
            _widget = widgetGo.AddComponent<SurvivalHUDWidget>();

            // Slider + Text children for Health
            var healthGo = new GameObject("HealthSlider");
            healthGo.transform.SetParent(widgetGo.transform);
            _healthSlider = healthGo.AddComponent<Slider>();
            var healthValGo = new GameObject("HealthValueText");
            healthValGo.transform.SetParent(healthGo.transform);
            _healthValueText = healthValGo.AddComponent<Text>();

            // Slider + Text children for Hunger
            var hungerGo = new GameObject("HungerSlider");
            hungerGo.transform.SetParent(widgetGo.transform);
            _hungerSlider = hungerGo.AddComponent<Slider>();
            var hungerValGo = new GameObject("HungerValueText");
            hungerValGo.transform.SetParent(hungerGo.transform);
            _hungerValueText = hungerValGo.AddComponent<Text>();

            // Slider + Text children for Morale
            var moraleGo = new GameObject("MoraleSlider");
            moraleGo.transform.SetParent(widgetGo.transform);
            _moraleSlider = moraleGo.AddComponent<Slider>();
            var moraleValGo = new GameObject("MoraleValueText");
            moraleValGo.transform.SetParent(moraleGo.transform);
            _moraleValueText = moraleValGo.AddComponent<Text>();

            // Survival system
            var systemGo = new GameObject("SurvivalSystem");
            _system = systemGo.AddComponent<SurvivalSystem>();
            _economy = new MockEconomy { RemoveResult = true, FoodAmount = 100 };
            _era = ScriptableObject.CreateInstance<EraDefinition>();
            _era.startingHealth = 100;
            _era.maxHunger = 100;
            _era.foodConsumptionRate = 1;
            _era.startingFood = 50;
            _system.Init(_era, _economy);

            // Wire widget to system and slider references
            _widget.SetSystem(_system);
            _widget.SetSliders(_healthSlider, _hungerSlider, _moraleSlider,
                               _healthValueText, _hungerValueText, _moraleValueText);
        }

        [TearDown]
        public void TearDown()
        {
            if (_root != null)
                UnityEngine.Object.DestroyImmediate(_root);
            if (_era != null)
                UnityEngine.Object.DestroyImmediate(_era);
        }

        [UnityTest]
        public IEnumerator Show_DisplaysInitialStats()
        {
            _widget.Show();
            yield return null;

            Assert.That(_healthSlider.value, Is.EqualTo(100));
            Assert.That(_healthValueText.text, Is.EqualTo("100"));
            Assert.That(_hungerSlider.value, Is.EqualTo(0));
            Assert.That(_hungerValueText.text, Is.EqualTo("0"));
            Assert.That(_moraleSlider.value, Is.EqualTo(100));
            Assert.That(_moraleValueText.text, Is.EqualTo("100"));
        }

        [UnityTest]
        public IEnumerator Hide_DeactivatesGameObject()
        {
            _widget.Show();
            yield return null;

            Assert.That(_widget.gameObject.activeInHierarchy, Is.True);

            _widget.Hide();
            yield return null;

            Assert.That(_widget.gameObject.activeInHierarchy, Is.False);
        }

        [UnityTest]
        public IEnumerator TickWithoutFood_UpdatesHungerSlider()
        {
            _economy.RemoveResult = false;
            _economy.FoodAmount = 0;
            _system.Init(_era, _economy);
            _widget.SetSystem(_system);
            _widget.Show();
            yield return null;

            _system.Tick();
            yield return null;

            Assert.That(_hungerSlider.value, Is.EqualTo(1));
            Assert.That(_hungerValueText.text, Is.EqualTo("1"));
        }

        [UnityTest]
        public IEnumerator TickAtMaxHunger_UpdatesHealthSlider()
        {
            _era.maxHunger = 1;
            _economy.RemoveResult = false;
            _economy.FoodAmount = 0;
            _system.Init(_era, _economy);
            _widget.SetSystem(_system);
            _widget.Show();
            yield return null;

            _system.Tick();
            yield return null;

            Assert.That(_healthSlider.value, Is.EqualTo(99));
            Assert.That(_healthValueText.text, Is.EqualTo("99"));
        }

        [UnityTest]
        public IEnumerator Tick_UpdatesWidgetViaEvent()
        {
            _widget.Show();
            yield return null;

            _economy.RemoveResult = false;
            _economy.FoodAmount = 0;

            _system.Tick();
            yield return null;

            Assert.That(_hungerSlider.value, Is.EqualTo(1),
                "Hunger slider should show 1 after one Tick without food");
            Assert.That(_hungerValueText.text, Is.EqualTo("1"));
        }

        [Test]
        public void Show_WithNullSystem_DoesNotThrow()
        {
            var widgetGo = new GameObject("OrphanWidget");
            var orphan = widgetGo.AddComponent<SurvivalHUDWidget>();

            Assert.DoesNotThrow(() => orphan.Show());

            UnityEngine.Object.DestroyImmediate(widgetGo);
        }

        [Test]
        public void Hide_WithoutShow_DoesNotThrow()
        {
            Assert.DoesNotThrow(() => _widget.Hide());
        }

        [Test]
        public void Refresh_AfterInit_ShowsCurrentStats()
        {
            _widget.SetSystem(_system);
            _widget.Refresh();

            Assert.That(_healthSlider.value, Is.EqualTo(100));
            Assert.That(_healthValueText.text, Is.EqualTo("100"));
            Assert.That(_hungerSlider.value, Is.EqualTo(0));
            Assert.That(_hungerValueText.text, Is.EqualTo("0"));
            Assert.That(_moraleSlider.value, Is.EqualTo(100));
            Assert.That(_moraleValueText.text, Is.EqualTo("100"));
        }

        [Test]
        public void MaxValues_FromSurvivalSystem()
        {
            _era.startingHealth = 50;
            _era.maxHunger = 75;
            _system.Init(_era, _economy);
            _widget.SetSystem(_system);
            _widget.Show();

            Assert.That(_healthSlider.maxValue, Is.EqualTo(50));
            Assert.That(_hungerSlider.maxValue, Is.EqualTo(75));
            Assert.That(_moraleSlider.maxValue, Is.EqualTo(100));
        }

        [UnityTest]
        public IEnumerator HealthSliderUpdated_OnTickWithoutFood()
        {
            _era.maxHunger = 1;
            _economy.RemoveResult = false;
            _economy.FoodAmount = 0;
            _system.Init(_era, _economy);
            _widget.SetSystem(_system);
            _widget.Show();
            yield return null;

            _system.Tick();
            yield return null;

            // Hunger hits max (1) → health drops from 100 to 99
            Assert.That(_healthSlider.value, Is.EqualTo(99));
            Assert.That(_healthValueText.text, Is.EqualTo("99"));
        }

        // ── Mock ─────────────────────────────────────────────────────

        private class MockEconomy : IEconomySystem
        {
            public int FoodAmount;
            public bool RemoveResult = true;

            public void Init(EraDefinition era) { FoodAmount = era.startingFood; }
            public int GetAmount(ResourceType type) => type == ResourceType.Food ? FoodAmount : 0;
            public void Add(ResourceType type, int amount) { if (type == ResourceType.Food) FoodAmount += amount; }
            public bool Remove(ResourceType type, int amount)
            {
                if (!RemoveResult) return false;
                FoodAmount -= amount;
                return true;
            }
            public bool CanAfford(ResourceAmount[] cost) => true;
#pragma warning disable 0067
            public event Action<ResourceType, int> OnResourcesChanged;
#pragma warning restore 0067
        }
    }
}
