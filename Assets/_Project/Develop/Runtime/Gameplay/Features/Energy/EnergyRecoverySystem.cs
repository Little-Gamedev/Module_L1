using Assets._Project.Develop.Runtime.Gameplay.EntitiesCore;
using Assets._Project.Develop.Runtime.Gameplay.EntitiesCore.Systems;
using Assets._Project.Develop.Runtime.Utilities.Reactive;
using System;

namespace Assets._Project.Develop.Runtime.Gameplay.Features.Energy
{
    public class EnergyRecoverySystem : IInitializableSystem, IUpdatableSystem
    {
        private const float RecoveryFraction = 0.1f;

        private ReactiveVariable<float> _currentEnergy;
        private ReactiveVariable<float> _maxEnergy;
        private ReactiveVariable<float> _recoveryInterval;
        private ReactiveVariable<float> _recoveryCurrentTime;
        private ReactiveVariable<bool> _isDead;

        public void OnInit(Entity entity)
        {
            _currentEnergy = entity.CurrentEnergy;
            _maxEnergy = entity.MaxEnergy;
            _recoveryInterval = entity.EnergyRecoveryInterval;
            _recoveryCurrentTime = entity.EnergyRecoveryCurrentTime;
            _isDead = entity.IsDead;

            _recoveryCurrentTime.Value = _recoveryInterval.Value;
        }

        public void OnUpdate(float deltaTime)
        {
            if (_isDead.Value)
                return;

            float interval = _recoveryInterval.Value;

            if (interval <= 0)
                throw new ArgumentOutOfRangeException(nameof(interval));

            _recoveryCurrentTime.Value -= deltaTime;

            while (_recoveryCurrentTime.Value <= 0)
            {
                _recoveryCurrentTime.Value += interval;

                float recoveredEnergy = _maxEnergy.Value * RecoveryFraction;

                _currentEnergy.Value = MathF.Min(
                    _currentEnergy.Value + recoveredEnergy,
                    _maxEnergy.Value);
            }
        }
    }
}