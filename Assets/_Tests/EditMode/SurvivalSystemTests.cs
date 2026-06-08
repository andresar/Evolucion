using System;
using Evolucion.Core;
using Evolucion.Systems.Survival;
using NUnit.Framework;
using UnityEngine;

namespace Evolucion.Tests.EditMode
{
    public class SurvivalSystemTests
    {
        private GameObject _go;
        private SurvivalSystem _system;
        private MockEconomy _economy;
        private EraDefinition _era;

        [SetUp]
        public void SetUp()
        {
            _go = new GameObject();
            _system = _go.AddComponent<SurvivalSystem>();
            _economy = new MockEconomy { RemoveResult = true, FoodAmount = 100 };
            _era = ScriptableObject.CreateInstance<EraDefinition>();
        }

        [TearDown]
        public void TearDown()
        {
            if (_go != null)
                UnityEngine.Object.DestroyImmediate(_go);
            if (_era != null)
                UnityEngine.Object.DestroyImmediate(_era);
        }

        // ─── Task 1.1: Init contract ─────────────────────────────────

        [Test]
        public void Init_SetsHealthFromEra()
        {
            _era.startingHealth = 100;
            _era.maxHunger = 100;
            _era.foodConsumptionRate = 1;
            _system.Init(_era, _economy);

            Assert.That(_system.Health, Is.EqualTo(100));
        }

        [Test]
        public void Init_SetsHungerToZero()
        {
            _era.startingHealth = 100;
            _era.maxHunger = 100;
            _era.foodConsumptionRate = 1;
            _system.Init(_era, _economy);

            Assert.That(_system.Hunger, Is.EqualTo(0));
        }

        [Test]
        public void Init_SetsMoraleToOneHundred()
        {
            _era.startingHealth = 100;
            _era.maxHunger = 100;
            _era.foodConsumptionRate = 1;
            _system.Init(_era, _economy);

            Assert.That(_system.Morale, Is.EqualTo(100));
        }

        // ─── Task 2.1: Tick behavior ─────────────────────────────────

        [Test]
        public void Tick_WithFood_DoesNotIncreaseHunger()
        {
            _economy.RemoveResult = true;
            _economy.FoodAmount = 50;
            _era.startingHealth = 100;
            _era.maxHunger = 100;
            _era.foodConsumptionRate = 1;
            _system.Init(_era, _economy);

            _system.Tick();

            Assert.That(_system.Hunger, Is.EqualTo(0));
        }

        [Test]
        public void Tick_WithoutFood_IncreasesHunger()
        {
            _economy.RemoveResult = false;
            _economy.FoodAmount = 0;
            _era.startingHealth = 100;
            _era.maxHunger = 100;
            _era.foodConsumptionRate = 1;
            _system.Init(_era, _economy);

            _system.Tick();

            Assert.That(_system.Hunger, Is.EqualTo(1));
        }

        [Test]
        public void Tick_MultipleWithoutFood_AccumulatesHunger()
        {
            _economy.RemoveResult = false;
            _economy.FoodAmount = 0;
            _era.startingHealth = 100;
            _era.maxHunger = 10;
            _era.foodConsumptionRate = 1;
            _system.Init(_era, _economy);

            _system.Tick();
            _system.Tick();
            _system.Tick();

            Assert.That(_system.Hunger, Is.EqualTo(3));
        }

        [Test]
        public void Tick_HungerReachesMax_DecreasesHealth()
        {
            _economy.RemoveResult = false;
            _economy.FoodAmount = 0;
            _era.startingHealth = 100;
            _era.maxHunger = 3;
            _era.foodConsumptionRate = 1;
            _system.Init(_era, _economy);

            _system.Tick(); // H=1
            _system.Tick(); // H=2
            _system.Tick(); // H=3 ≥ max, Health-- → 99

            Assert.That(_system.Health, Is.EqualTo(99));
            Assert.That(_system.Hunger, Is.EqualTo(3));
        }

        [Test]
        public void Tick_WithFood_CallsEconomyRemoveWithRate()
        {
            _economy.RemoveResult = true;
            _economy.FoodAmount = 50;
            _era.startingHealth = 100;
            _era.maxHunger = 100;
            _era.foodConsumptionRate = 3;
            _system.Init(_era, _economy);

            _system.Tick();

            Assert.That(_economy.LastRemoveType, Is.EqualTo(ResourceType.Food));
            Assert.That(_economy.LastRemoveAmount, Is.EqualTo(3));
        }

        // ─── Task 4.1: Edge cases & clamp ───────────────────────────

        [Test]
        public void Tick_HealthClampedToZero()
        {
            _economy.RemoveResult = false;
            _economy.FoodAmount = 0;
            _era.startingHealth = 3;
            _era.maxHunger = 1;
            _era.foodConsumptionRate = 1;
            _system.Init(_era, _economy);

            _system.Tick(); // H=max, Health=2
            _system.Tick(); // H=max, Health=1
            _system.Tick(); // H=max, Health=0
            _system.Tick(); // Health stays 0 (clamped)

            Assert.That(_system.Health, Is.EqualTo(0));
        }

        [Test]
        public void Tick_HungerClampedToMax()
        {
            _economy.RemoveResult = false;
            _economy.FoodAmount = 0;
            _era.startingHealth = 100;
            _era.maxHunger = 2;
            _era.foodConsumptionRate = 1;
            _system.Init(_era, _economy);

            _system.Tick(); // H=1
            _system.Tick(); // H=2 (clamped), Health=99
            _system.Tick(); // H=2 (clamped), Health=98

            Assert.That(_system.Hunger, Is.EqualTo(2));
        }

        [Test]
        public void Tick_MoraleNeverModified()
        {
            _era.startingHealth = 100;
            _era.maxHunger = 100;
            _era.foodConsumptionRate = 1;
            _system.Init(_era, _economy);

            int before = _system.Morale;
            _system.Tick();
            _system.Tick();
            _system.Tick();

            Assert.That(_system.Morale, Is.EqualTo(before));
        }

        // ─── Task 4.1: Event fidelity ───────────────────────────────

        [Test]
        public void Tick_FiresHungerChangedEvent()
        {
            _economy.RemoveResult = false;
            _economy.FoodAmount = 0;
            _era.startingHealth = 100;
            _era.maxHunger = 100;
            _era.foodConsumptionRate = 1;
            _system.Init(_era, _economy);

            int firedValue = -1;
            int fireCount = 0;
            _system.OnHungerChanged += v => { firedValue = v; fireCount++; };

            _system.Tick();

            Assert.That(fireCount, Is.EqualTo(1));
            Assert.That(firedValue, Is.EqualTo(1));
        }

        [Test]
        public void Tick_FiresHealthChangedEvent_WhenHungerExceedsMax()
        {
            _economy.RemoveResult = false;
            _economy.FoodAmount = 0;
            _era.startingHealth = 100;
            _era.maxHunger = 1;
            _era.foodConsumptionRate = 1;
            _system.Init(_era, _economy);

            int firedValue = -1;
            int fireCount = 0;
            _system.OnHealthChanged += v => { firedValue = v; fireCount++; };

            _system.Tick();

            Assert.That(fireCount, Is.EqualTo(1));
            Assert.That(firedValue, Is.EqualTo(99));
        }

        [Test]
        public void Tick_FiresEventOnlyOncePerChange()
        {
            _economy.RemoveResult = false;
            _economy.FoodAmount = 0;
            _era.startingHealth = 100;
            _era.maxHunger = 1;
            _era.foodConsumptionRate = 1;
            _system.Init(_era, _economy);

            int healthFires = 0;
            int hungerFires = 0;
            _system.OnHealthChanged += v => healthFires++;
            _system.OnHungerChanged += v => hungerFires++;

            // Tick 1: Hunger 0→1, Health 100→99 (maxHunger=1)
            _system.Tick();
            Assert.That(hungerFires, Is.EqualTo(1), "Hunger should fire once after first tick");
            Assert.That(healthFires, Is.EqualTo(1), "Health should fire once after first tick");

            // Tick 2: no change (Hunger clamped at 1, Health 99 no change)
            _system.Tick();
            Assert.That(hungerFires, Is.EqualTo(1), "Hunger should NOT fire when unchanged");
            Assert.That(healthFires, Is.EqualTo(2), "Health should fire again (98)");

            // Tick 3
            _system.Tick();
            Assert.That(hungerFires, Is.EqualTo(1), "Hunger should still NOT fire");
            Assert.That(healthFires, Is.EqualTo(3), "Health should fire again (97)");
        }

        [Test]
        public void Tick_DoesNotFireAnyEvent_WhenNothingChanges()
        {
            _economy.RemoveResult = true;
            _economy.FoodAmount = 50;
            _era.startingHealth = 100;
            _era.maxHunger = 100;
            _era.foodConsumptionRate = 1;
            _system.Init(_era, _economy);

            int fireCount = 0;
            _system.OnHealthChanged += v => fireCount++;
            _system.OnHungerChanged += v => fireCount++;
            _system.OnMoraleChanged += v => fireCount++;

            _system.Tick();

            Assert.That(fireCount, Is.EqualTo(0));
        }

        [Test]
        public void Cleanup_StopsCoroutine_DoesNotThrow()
        {
            _era.startingHealth = 100;
            _era.maxHunger = 100;
            _era.foodConsumptionRate = 1;
            _system.Init(_era, _economy);

            Assert.DoesNotThrow(() => _system.Cleanup());
        }

        // ─── Mock economy ────────────────────────────────────────────

        private class MockEconomy : IEconomySystem
        {
            public int FoodAmount;
            public bool RemoveResult = true;
            public ResourceType? LastRemoveType;
            public int? LastRemoveAmount;

            public void Init(EraDefinition era) { FoodAmount = era.startingFood; }
            public int GetAmount(ResourceType type) => type == ResourceType.Food ? FoodAmount : 0;
            public void Add(ResourceType type, int amount) { if (type == ResourceType.Food) FoodAmount += amount; }

            public bool Remove(ResourceType type, int amount)
            {
                LastRemoveType = type;
                LastRemoveAmount = amount;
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
