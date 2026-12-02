using Assets._Project.Develop.Runtime.Gameplay.EntitiesCore;
using Assets._Project.Develop.Runtime.Infrastructure.DI;
using UnityEngine;

namespace Assets._Project.Develop.Runtime.Gameplay
{
    public class TestGameplay : MonoBehaviour
    {
        private EntitiesFactory _entitiesFactory;

        private Entity _ghost;

        public void Initialize(DIContainer container)
        {
            _entitiesFactory = container.Resolve<EntitiesFactory>();
        }

        public void Run()
        {
            _ghost = _entitiesFactory.CreateGhost(new Vector3(-2, 0, 0));
        }

        public void UpdateInput()
        {
            if (Input.GetKeyDown(KeyCode.Space))
                _ghost.TakeDamageRequest.Invoke(50);

            if (_ghost.IsDead.Value)
                return;

            Vector3 input = new Vector3(
                Input.GetAxisRaw("Horizontal"),
                0,
                Input.GetAxisRaw("Vertical"));

            SetDirectionFor(_ghost, input);
        }

        private void SetDirectionFor(Entity entity, Vector3 direction)
        {
            entity.MoveDirection.Value = direction;
            entity.RotationDirection.Value = direction;
        }
    }
}