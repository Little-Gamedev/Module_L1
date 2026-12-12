using Assets._Project.Develop.Runtime.Gameplay.EntitiesCore;
using Assets._Project.Develop.Runtime.Gameplay.EntitiesCore.Systems;
using Assets._Project.Develop.Runtime.Utilities.Reactive;
using System;

namespace Assets._Project.Develop.Runtime.Gameplay.Features.Attack
{
    public class AttackDelayEndTriggerSystem :
        IInitializableSystem,
        IDisposableSystem
    {
        private ReactiveEvent _attackDelayEndEvent;
        private ReactiveEvent _startAttackEvent;

        private ReactiveVariable<float> _delay;
        private ReactiveVariable<float> _attackProcessCurrentTime;
        private ReactiveVariable<bool> _inAttackProcess;

        private bool _alreadyAttacked;

        private IDisposable _timerDisposable;
        private IDisposable _startAttackDisposable;

        public void OnInit(Entity entity)
        {
            _attackDelayEndEvent = entity.AttackDelayEndEvent;
            _startAttackEvent = entity.StartAttackEvent;

            _delay = entity.AttackDelayTime;
            _attackProcessCurrentTime = entity.AttackProcessCurrentTime;
            _inAttackProcess = entity.InAttackProcess;

            _timerDisposable =
                _attackProcessCurrentTime.Subscribe(OnTimerChanged);

            _startAttackDisposable =
                _startAttackEvent.Subscribe(OnStartAttack);
        }

        private void OnStartAttack()
        {
            _alreadyAttacked = false;
        }

        private void OnTimerChanged(float oldTime, float currentTime)
        {
            if (_inAttackProcess.Value == false)
                return;

            if (_alreadyAttacked)
                return;

            if (currentTime < _delay.Value)
                return;

            _alreadyAttacked = true;

            _attackDelayEndEvent.Invoke();
        }

        public void OnDispose()
        {
            _timerDisposable.Dispose();
            _startAttackDisposable.Dispose();
        }
    }
}