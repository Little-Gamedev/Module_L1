using Assets._Project.Develop.Runtime.Gameplay.EntitiesCore;
using Assets._Project.Develop.Runtime.Gameplay.Features.AI;
using Assets._Project.Develop.Runtime.Infrastructure;
using Assets._Project.Develop.Runtime.Infrastructure.DI;
using Assets._Project.Develop.Runtime.Utilities.SceneManagement;
using System.Collections;
using UnityEngine;

namespace Assets._Project.Develop.Runtime.Gameplay.Infrastructure
{
    public class GameplayBootstrap : SceneBootstrap
    {
        [SerializeField] private GameplayController _gameplayController;

        private DIContainer _container;
        private EntitiesLifeContext _entitiesLifeContext;
        private AIBrainsContext _brainsContext;

        private bool _isRunning;

        public override void ProcessRegistrations(
            DIContainer container,
            IInputSceneArgs sceneArgs = null)
        {
            _container = container;

            GameplayContextRegistrations.Process(_container);
        }

        public override IEnumerator Initialize()
        {
            _entitiesLifeContext = _container.Resolve<EntitiesLifeContext>();
            _brainsContext = _container.Resolve<AIBrainsContext>();

            _gameplayController.Initialize(_container);

            yield break;
        }

        public override void Run()
        {
            _gameplayController.Run();

            _isRunning = true;
        }

        private void Update()
        {
            if (_isRunning == false)
                return;

            _gameplayController.UpdateDemo();

            _brainsContext.Update(Time.deltaTime);
            _entitiesLifeContext.Update(Time.deltaTime);
        }

        private void OnDestroy()
        {
            _isRunning = false;
        }
    }
}