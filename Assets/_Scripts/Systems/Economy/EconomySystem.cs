using System;
using System.Collections.Generic;
using System.Linq;
using Evolucion.Core;
using UnityEngine;

namespace Evolucion.Systems.Economy
{
    public class EconomySystem : BaseSystem, IEconomySystem
    {
        private Dictionary<ResourceType, int> _resources = new();

        public event Action<ResourceType, int> OnResourcesChanged;

        public override void Init() { }

        public void Init(EraDefinition era)
        {
            _resources = new Dictionary<ResourceType, int>
            {
                { ResourceType.Food, Mathf.Max(0, era.startingFood) },
                { ResourceType.Wood, Mathf.Max(0, era.startingWood) },
                { ResourceType.Stone, Mathf.Max(0, era.startingStone) },
                { ResourceType.Gold, Mathf.Max(0, era.startingGold) },
                { ResourceType.Population, Mathf.Max(1, era.startingPopulation) }
            };

            // Notify widgets so they pick up initial values even if they subscribed late
            foreach (var kvp in _resources)
                OnResourcesChanged?.Invoke(kvp.Key, kvp.Value);
        }

        public int GetAmount(ResourceType type) =>
            _resources.TryGetValue(type, out var amount) ? amount : 0;

        public void Add(ResourceType type, int amount)
        {
            if (amount <= 0) return;
            _resources[type] = GetAmount(type) + amount;
            OnResourcesChanged?.Invoke(type, +amount);
        }

        public bool Remove(ResourceType type, int amount)
        {
            if (amount <= 0) return false;
            if (GetAmount(type) < amount) return false;
            _resources[type] = GetAmount(type) - amount;
            OnResourcesChanged?.Invoke(type, -amount);
            return true;
        }

        /// <summary>
        /// Set a resource to an exact amount (for save/load restore).
        /// </summary>
        public void SetAmount(ResourceType type, int amount)
        {
            if (amount < 0) amount = 0;
            _resources[type] = amount;
            OnResourcesChanged?.Invoke(type, 0);
        }

        public bool CanAfford(ResourceAmount[] cost)
        {
            if (cost == null) return true;
            return cost.All(c => GetAmount(c.Type) >= c.Amount);
        }
    }
}
