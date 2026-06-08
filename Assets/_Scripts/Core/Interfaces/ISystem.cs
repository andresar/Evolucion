using System;

namespace Evolucion.Core
{
    public interface IEconomySystem
    {
        void Init(EraDefinition era);
        int GetAmount(ResourceType type);
        void Add(ResourceType type, int amount);
        bool Remove(ResourceType type, int amount);
        bool CanAfford(ResourceAmount[] cost);
        event Action<ResourceType, int> OnResourcesChanged;
    }
    public interface ISurvivalSystem
    {
        int Health { get; }
        int Hunger { get; }
        int Morale { get; }
        int MaxHealth { get; }
        int MaxHunger { get; }
        void Tick();
        void Init(EraDefinition era, IEconomySystem economy);
        event Action<int> OnHealthChanged;
        event Action<int> OnHungerChanged;
        event Action<int> OnMoraleChanged;
    }
    public interface ICraftingSystem { }
    public interface ITechnologySystem { }
    public interface IAutomationSystem { }
    public interface IEducationSystem { }
}
