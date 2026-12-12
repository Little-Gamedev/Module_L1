using Assets._Project.Develop.Runtime.Gameplay.EntitiesCore;
using Assets._Project.Develop.Runtime.Utilities.Conditions;
using Assets._Project.Develop.Runtime.Utilities.Reactive;
using Assets._Project.Develop.Runtime.Utilities.StateMachineCore;
using UnityEngine;

namespace Assets._Project.Develop.Runtime.Gameplay.Features.AI.States
{
    public class TargetTeleportationState : State, IUpdatableState
    {
        private readonly ITargetSelector _targetSelector;
        private readonly EntitiesLifeContext _entitiesLifeContext;

        private readonly Rigidbody _rigidbody;
        private readonly ReactiveVariable<Vector3> _teleportOffset;
        private readonly ReactiveEvent _teleportRequest;
        private readonly ICompositeCondition _canTeleport;

        private readonly float _teleportInterval;

        private float _time;

        public TargetTeleportationState(
            Entity entity,
            ITargetSelector targetSelector,
            EntitiesLifeContext entitiesLifeContext,
            float teleportInterval)
        {
            _targetSelector = targetSelector;
            _entitiesLifeContext = entitiesLifeContext;

            _rigidbody = entity.Rigidbody;
            _teleportOffset = entity.TeleportOffset;
            _teleportRequest = entity.TeleportRequest;
            _canTeleport = entity.CanTeleport;

            _teleportInterval = teleportInterval;
        }

        public override void Enter()
        {
            base.Enter();

            _time = 0;
        }

        public void Update(float deltaTime)
        {
            _time += deltaTime;

            if (_time < _teleportInterval)
                return;

            _time = 0;

            if (_canTeleport.Evaluate() == false)
                return;

            Entity target = _targetSelector.SelectTargetFrom(
                _entitiesLifeContext.Entities);

            if (target == null)
                return;

            Vector3 offset = target.Rigidbody.position
                - _rigidbody.position;

            _teleportOffset.Value = offset;

            _teleportRequest.Invoke();
        }
    }
}