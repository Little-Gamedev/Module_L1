using Assets._Project.Develop.Runtime.Gameplay.EntitiesCore;
using Assets._Project.Develop.Runtime.Utilities.Reactive;

namespace Assets._Project.Develop.Runtime.Gameplay.Features.Energy
{
    public class CurrentEnergy : IEntityComponent
    {
        public ReactiveVariable<float> Value;
    }

    public class MaxEnergy : IEntityComponent
    {
        public ReactiveVariable<float> Value;
    }

    public class EnergyRecoveryInterval : IEntityComponent
    {
        public ReactiveVariable<float> Value;
    }

    public class EnergyRecoveryCurrentTime : IEntityComponent
    {
        public ReactiveVariable<float> Value;
    }
}