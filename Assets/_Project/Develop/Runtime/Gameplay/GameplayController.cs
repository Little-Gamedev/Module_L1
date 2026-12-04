using Assets._Project.Develop.Runtime.Gameplay.EntitiesCore;
using Assets._Project.Develop.Runtime.Infrastructure.DI;
using System;
using UnityEngine;

namespace Assets._Project.Develop.Runtime.Gameplay
{
    public class GameplayController : MonoBehaviour
    {
        private EntitiesFactory _entitiesFactory;
        private Entity _teleporter;

        private IDisposable _energyChangedDisposable;

        public void Initialize(DIContainer container)
        {
            _entitiesFactory = container.Resolve<EntitiesFactory>();
        }

        public void Run()
        {
            _teleporter = _entitiesFactory.CreateTeleporter(
                new Vector3(-2, 0, 0));

            _entitiesFactory.CreateGhost(Vector3.zero);

            _energyChangedDisposable = _teleporter.CurrentEnergy.Subscribe(
                OnEnergyChanged);

            Debug.Log(
                $"[Energy] Старт: {_teleporter.CurrentEnergy.Value} / " +
                $"{_teleporter.MaxEnergy.Value}.");
        }

        public void UpdateInput()
        {
            if (Input.GetKeyDown(KeyCode.H))
            {
                float healthBefore = _teleporter.CurrentHealth.Value;

                _teleporter.TakeDamageRequest.Invoke(50);

                Debug.Log(
                    $"[Health] {healthBefore} -> " +
                    $"{_teleporter.CurrentHealth.Value} / " +
                    $"{_teleporter.MaxHealth.Value}.");
            }

            if (Input.GetKeyDown(KeyCode.Space) == false)
                return;

            float energyBefore = _teleporter.CurrentEnergy.Value;

            _teleporter.TeleportRequest.Invoke();

            Debug.Log(
                $"[Energy] Запрос: {energyBefore} -> " +
                $"{_teleporter.CurrentEnergy.Value}. " +
                $"Цена: {_teleporter.TeleportEnergyCost.Value}.");
        }

        private void OnEnergyChanged(float oldValue, float newValue)
        {
            Debug.Log(
                $"[Energy] Изменение: {oldValue} -> {newValue} / " +
                $"{_teleporter.MaxEnergy.Value}.");
        }

        private void OnDestroy()
        {
            _energyChangedDisposable?.Dispose();
        }
    }
}