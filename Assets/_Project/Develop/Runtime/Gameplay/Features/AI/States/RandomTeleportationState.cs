using Assets._Project.Develop.Runtime.Gameplay.EntitiesCore;
using Assets._Project.Develop.Runtime.Utilities.Conditions;
using Assets._Project.Develop.Runtime.Utilities.Reactive;
using Assets._Project.Develop.Runtime.Utilities.StateMachineCore;
using UnityEngine;

namespace Assets._Project.Develop.Runtime.Gameplay.Features.AI.States
{
    public class RandomTeleportationState : State, IUpdatableState
    {
        private readonly ReactiveVariable<Vector3> _teleportOffset;
        private readonly ReactiveVariable<float> _teleportRadius;

        private readonly ReactiveEvent _teleportRequest;
        private readonly ICompositeCondition _canTeleport;

        private readonly float _teleportInterval;

        private float _time;

        public RandomTeleportationState(
            Entity entity,
            float teleportInterval)
        {
            _teleportOffset = entity.TeleportOffset;
            _teleportRadius = entity.TeleportRadius;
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

            Vector2 offset = Random.insideUnitCircle
                * _teleportRadius.Value;

            _teleportOffset.Value = new Vector3(
                offset.x,
                0,
                offset.y);

            _teleportRequest.Invoke();
        }
    }
}