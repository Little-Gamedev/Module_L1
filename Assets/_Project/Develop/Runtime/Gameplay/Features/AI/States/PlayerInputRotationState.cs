using Assets._Project.Develop.Runtime.Gameplay.EntitiesCore;
using Assets._Project.Develop.Runtime.Gameplay.Features.InputFeature;
using Assets._Project.Develop.Runtime.Utilities.Reactive;
using Assets._Project.Develop.Runtime.Utilities.StateMachineCore;
using UnityEngine;

namespace Assets._Project.Develop.Runtime.Gameplay.Features.AI.States
{
    public class PlayerInputRotationState : State, IUpdatableState
    {
        private readonly IInputService _inputService;
        private readonly ReactiveVariable<Vector3> _rotationDirection;
        private readonly Rigidbody _rigidbody;

        private readonly float _mouseSensitivity;

        public PlayerInputRotationState(
            Entity entity,
            IInputService inputService,
            float mouseSensitivity)
        {
            _inputService = inputService;
            _rotationDirection = entity.RotationDirection;
            _rigidbody = entity.Rigidbody;
            _mouseSensitivity = mouseSensitivity;
        }

        public override void Enter()
        {
            base.Enter();

            _rotationDirection.Value =
                _rigidbody.rotation * Vector3.forward;
        }

        public void Update(float deltaTime)
        {
            float angle = _inputService.MouseDeltaX
                * _mouseSensitivity;

            Quaternion rotation = Quaternion.AngleAxis(
                angle,
                Vector3.up);

            _rotationDirection.Value =
                rotation * _rotationDirection.Value;
        }

        public override void Exit()
        {
            base.Exit();

            _rotationDirection.Value = Vector3.zero;
        }
    }
}