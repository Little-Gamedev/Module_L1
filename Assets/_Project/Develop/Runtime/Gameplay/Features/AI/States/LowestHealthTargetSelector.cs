using Assets._Project.Develop.Runtime.Gameplay.EntitiesCore;
using Assets._Project.Develop.Runtime.Gameplay.Features.ApplyDamage;
using Assets._Project.Develop.Runtime.Utilities.Conditions;
using Assets._Project.Develop.Runtime.Utilities.Reactive;
using System.Collections.Generic;
using UnityEngine;

namespace Assets._Project.Develop.Runtime.Gameplay.Features.AI.States
{
    public class LowestHealthTargetSelector : ITargetSelector
    {
        private readonly Entity _source;

        public LowestHealthTargetSelector(Entity entity)
        {
            _source = entity;
        }

        public Entity SelectTargetFrom(IEnumerable<Entity> targets)
        {
            Entity selectedTarget = null;

            float minHealth = float.MaxValue;

            foreach (Entity target in targets)
            {
                if (target == _source || target.IsInit == false)
                    continue;

                if (target.HasComponent<TakeDamageRequest>() == false)
                    continue;

                if (target.TryGetCurrentHealth(out ReactiveVariable<float> health) == false)
                    continue;

                if (health.Value <= 0)
                    continue;

                if (target.TryGetIsDead(out ReactiveVariable<bool> isDead)
                    && isDead.Value)
                    continue;

                if (target.TryGetCanApplyDamage(out ICompositeCondition canApplyDamage)
                    && canApplyDamage.Evaluate() == false)
                    continue;

                if (target.TryGetRigidbody(out Rigidbody rigidbody) == false
                    || rigidbody == null)
                    continue;

                if (health.Value < minHealth)
                {
                    minHealth = health.Value;
                    selectedTarget = target;
                }
            }

            return selectedTarget;
        }
    }
}