using System;
using Evolucion.Core;
using Evolucion.Systems.Economy;
using NUnit.Framework;
using UnityEngine;

namespace Evolucion.Tests.EditMode
{
    public class EconomySystemTests
    {
        private GameObject _go;
        private EconomySystem _economy;
        private EraDefinition _era;

        [SetUp]
        public void SetUp()
        {
            _go = new GameObject();
            _economy = _go.AddComponent<EconomySystem>();
            _era = ScriptableObject.CreateInstance<EraDefinition>();

            _era.startingFood = 10;
            _era.startingWood = 15;
            _era.startingStone = 20;
            _era.startingGold = 5;
            _era.startingPopulation = 2;

            _economy.Init(_era);
        }

        [TearDown]
        public void TearDown()
        {
            if (_go != null)
                UnityEngine.Object.DestroyImmediate(_go);
            if (_era != null)
                UnityEngine.Object.DestroyImmediate(_era);
        }

        [Test]
        public void Instantiation_EmptyDictionary()
        {
            var go = new GameObject();
            var economy = go.AddComponent<EconomySystem>();

            Assert.That(economy.GetAmount(ResourceType.Food), Is.EqualTo(0));
            Assert.That(economy.GetAmount(ResourceType.Wood), Is.EqualTo(0));

            UnityEngine.Object.DestroyImmediate(go);
        }

        [Test]
        public void Init_EraDefinition_MapsAllResources()
        {
            Assert.That(_economy.GetAmount(ResourceType.Food), Is.EqualTo(10));
            Assert.That(_economy.GetAmount(ResourceType.Wood), Is.EqualTo(15));
            Assert.That(_economy.GetAmount(ResourceType.Stone), Is.EqualTo(20));
            Assert.That(_economy.GetAmount(ResourceType.Gold), Is.EqualTo(5));
            Assert.That(_economy.GetAmount(ResourceType.Population), Is.EqualTo(2));
        }

        [Test]
        public void Add_IncrementsAmount()
        {
            _economy.Add(ResourceType.Food, 5);
            Assert.That(_economy.GetAmount(ResourceType.Food), Is.EqualTo(15));
        }

        [Test]
        public void Remove_DecrementsAmount()
        {
            _economy.Remove(ResourceType.Food, 3);
            Assert.That(_economy.GetAmount(ResourceType.Food), Is.EqualTo(7));
        }

        [Test]
        public void Remove_Insufficient_ReturnsFalse()
        {
            bool result = _economy.Remove(ResourceType.Food, 999);
            Assert.That(result, Is.False);
            Assert.That(_economy.GetAmount(ResourceType.Food), Is.EqualTo(10));
        }

        [Test]
        public void CanAfford_ValidCost_ReturnsTrue()
        {
            var cost = new ResourceAmount[]
            {
                new ResourceAmount { Type = ResourceType.Food, Amount = 5 },
                new ResourceAmount { Type = ResourceType.Wood, Amount = 10 }
            };
            Assert.That(_economy.CanAfford(cost), Is.True);
        }

        [Test]
        public void CanAfford_Excessive_ReturnsFalse()
        {
            var cost = new ResourceAmount[]
            {
                new ResourceAmount { Type = ResourceType.Food, Amount = 999 }
            };
            Assert.That(_economy.CanAfford(cost), Is.False);
        }

        [Test]
        public void OnResourcesChanged_FiresOnAdd()
        {
            ResourceType? receivedType = null;
            int receivedDelta = 0;
            _economy.OnResourcesChanged += (type, delta) =>
            {
                receivedType = type;
                receivedDelta = delta;
            };

            _economy.Add(ResourceType.Wood, 7);

            Assert.That(receivedType, Is.EqualTo(ResourceType.Wood));
            Assert.That(receivedDelta, Is.EqualTo(7));
        }

        [Test]
        public void OnResourcesChanged_FiresOnRemove()
        {
            ResourceType? receivedType = null;
            int receivedDelta = 0;
            _economy.OnResourcesChanged += (type, delta) =>
            {
                receivedType = type;
                receivedDelta = delta;
            };

            _economy.Remove(ResourceType.Stone, 5);

            Assert.That(receivedType, Is.EqualTo(ResourceType.Stone));
            Assert.That(receivedDelta, Is.EqualTo(-5));
        }
    }
}
