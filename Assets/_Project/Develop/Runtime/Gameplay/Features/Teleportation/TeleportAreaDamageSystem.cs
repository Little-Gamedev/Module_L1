using Assets._Project.Develop.Runtime.Gameplay.EntitiesCore;
using Assets._Project.Develop.Runtime.Gameplay.EntitiesCore.Systems;
using Assets._Project.Develop.Runtime.Gameplay.Features.ApplyDamage;
using Assets._Project.Develop.Runtime.Utilities.Reactive;
using System;
using System.Collections.Generic;
using UnityEngine;

namespace Assets._Project.Develop.Runtime.Gameplay.Features.Teleportation
{
    public class TeleportAreaDamageSystem : IInitializableSystem, IDisposableSystem
    {
        private readonly CollidersRegistryService _collidersRegistryService;
        private readonly HashSet<Entity> _damagedEntities = new();

        private Entity _source;

        private ReactiveVariable<float> _damage;
        private ReactiveVariable<float> _damageRadius;

        private IDisposable _teleportDisposable;

        public TeleportAreaDamageSystem(
            CollidersRegistryService collidersRegistryService)
        {
            _collidersRegistryService = collidersRegistryService;
        }

        public void OnInit(Entity entity)
        {
            _source = entity;

            _damage = entity.TeleportDamage;
            _damageRadius = entity.TeleportDamageRadius;

            _teleportDisposable = entity.TeleportEvent.Subscribe(
                OnTeleported);
        }

        public void OnDispose()
        {
            _teleportDisposable.Dispose();

            _damagedEntities.Clear();
        }

        private void OnTeleported(Vector3 position)
        {
            _damagedEntities.Clear();

            Collider[] colliders = Physics.OverlapSphere(
                position,
                _damageRadius.Value,
                Physics.AllLayers,
                QueryTriggerInteraction.Ignore);

            foreach (Collider collider in colliders)
            {
                Entity target = _collidersRegistryService.GetBy(collider);

                if (target == null || target == _source)
                    continue;

                if (_damagedEntities.Add(target) == false)
                    continue;

                if (target.TryGetComponent(out TakeDamageRequest damageRequest))
                    damageRequest.Value.Invoke(_damage.Value);
            }
        }
    }
}