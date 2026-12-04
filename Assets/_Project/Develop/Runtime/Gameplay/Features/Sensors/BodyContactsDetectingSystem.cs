using Assets._Project.Develop.Runtime.Gameplay.EntitiesCore;
using Assets._Project.Develop.Runtime.Gameplay.EntitiesCore.Systems;
using Assets._Project.Develop.Runtime.Utilities;
using UnityEngine;

namespace Assets._Project.Develop.Runtime.Gameplay.Features.Sensors
{
    public class BodyContactsDetectingSystem : IInitializableSystem, IUpdatableSystem
    {
        private Buffer<Collider> _contacts;
        private LayerMask _mask;
        private CapsuleCollider _body;

        public void OnInit(Entity entity)
        {
            _contacts = entity.ContactCollidersBuffer;
            _mask = entity.ContactsDetectingMask;
            _body = entity.BodyCollider;
        }

        public void OnUpdate(float deltaTime)
        {
            Transform bodyTransform = _body.transform;
            Vector3 scale = bodyTransform.lossyScale;
            Vector3 center = bodyTransform.TransformPoint(_body.center);

            float radius = _body.radius *
                Mathf.Max(Mathf.Abs(scale.x), Mathf.Abs(scale.z));

            float halfSegment = Mathf.Max(
                _body.height * Mathf.Abs(scale.y) * 0.5f - radius,
                0f);

            Vector3 offset = bodyTransform.up * halfSegment;

            _contacts.Count = Physics.OverlapCapsuleNonAlloc(
                center - offset,
                center + offset,
                radius,
                _contacts.Items,
                _mask,
                QueryTriggerInteraction.Ignore);

            RemoveSelfFromContacts();

            //Debug.Log("Контакты: " + _contacts.Count);
        }

        private void RemoveSelfFromContacts()
        {
            int indexToRemove = -1;

            for (int i = 0; i < _contacts.Count; i++)
            {
                if (_contacts.Items[i] == _body)
                {
                    indexToRemove = i;
                    break;
                }
            }

            if (indexToRemove >= 0)
            {
                for (int i = indexToRemove; i < _contacts.Count - 1; i++)
                {
                    _contacts.Items[i] = _contacts.Items[i + 1];
                }

                _contacts.Count--;
            }
        }
    }
}