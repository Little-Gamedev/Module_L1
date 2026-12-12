using Assets._Project.Develop.Runtime.Gameplay.EntitiesCore;
using Assets._Project.Develop.Runtime.Gameplay.EntitiesCore.Systems;
using Assets._Project.Develop.Runtime.Utilities.Conditions;
using Assets._Project.Develop.Runtime.Utilities.Reactive;
using System;
using UnityEngine;

namespace Assets._Project.Develop.Runtime.Gameplay.Features.Teleportation
{
    public class TeleportationSystem : IInitializableSystem, IDisposableSystem
    {
        private Rigidbody _rigidbody;

        private ReactiveVariable<Vector3> _teleportOffset;

        private ReactiveVariable<float> _currentEnergy;
        private ReactiveVariable<float> _teleportRadius;
        private ReactiveVariable<float> _teleportEnergyCost;

        private ReactiveEvent<Vector3> _teleportEvent;
        private ICompositeCondition _canTeleport;

        private IDisposable _requestDisposable;

        public void OnInit(Entity entity)
        {
            _rigidbody = entity.Rigidbody;

            _teleportOffset = entity.TeleportOffset;

            _currentEnergy = entity.CurrentEnergy;
            _teleportRadius = entity.TeleportRadius;
            _teleportEnergyCost = entity.TeleportEnergyCost;

            _teleportEvent = entity.TeleportEvent;
            _canTeleport = entity.CanTeleport;

            _requestDisposable = entity.TeleportRequest.Subscribe(
                OnTeleportRequest);
        }

        public void OnDispose()
        {
            _requestDisposable.Dispose();
        }

        private void OnTeleportRequest()
        {
            if (_canTeleport.Evaluate() == false)
                return;

            Vector3 offset = _teleportOffset.Value;

            offset.y = 0;

            offset = Vector3.ClampMagnitude(
                offset,
                _teleportRadius.Value);

            Vector3 destination = _rigidbody.position + offset;

            _rigidbody.position = destination;

            _currentEnergy.Value -= _teleportEnergyCost.Value;

            _teleportEvent.Invoke(destination);
        }
    }
}