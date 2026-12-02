using Assets._Project.Develop.Runtime.Gameplay.EntitiesCore;
using Assets._Project.Develop.Runtime.Infrastructure.DI;
using UnityEngine;

namespace Assets._Project.Develop.Runtime.Gameplay
{
    public class GameplayController : MonoBehaviour
    {
        private EntitiesFactory _entitiesFactory;
        private Entity _teleporter;

        public void Initialize(DIContainer container)
        {
            _entitiesFactory = container.Resolve<EntitiesFactory>();
        }

        public void Run()
        {
            _teleporter = _entitiesFactory.CreateTeleporter(
                new Vector3(-2, 0, 0));

            _entitiesFactory.CreateGhost(Vector3.zero);
        }

        public void UpdateInput()
        {
            if (Input.GetKeyDown(KeyCode.Space))
                _teleporter.TeleportRequest.Invoke();
        }
    }
}