using Assets._Project.Develop.Runtime.Gameplay.EntitiesCore;
using Assets._Project.Develop.Runtime.Gameplay.Features.AI.States;
using Assets._Project.Develop.Runtime.Gameplay.Features.InputFeature;
using Assets._Project.Develop.Runtime.Infrastructure.DI;
using Assets._Project.Develop.Runtime.Utilities.Conditions;
using UnityEngine;

namespace Assets._Project.Develop.Runtime.Gameplay.Features.AI
{
    public class BrainsFactory
    {
        private const float MinimumEnergyFraction = 0.4f;
        private const float MouseRotationSensitivity = 5f;

        private readonly AIBrainsContext _brainsContext;
        private readonly EntitiesLifeContext _entitiesLifeContext;
        private readonly IInputService _inputService;

        public BrainsFactory(DIContainer container)
        {
            _brainsContext = container.Resolve<AIBrainsContext>();
            _entitiesLifeContext = container.Resolve<EntitiesLifeContext>();
            _inputService = container.Resolve<IInputService>();
        }

        public StateMachineBrain CreateRandomTeleporterBrain(
            Entity entity,
            float teleportInterval)
        {
            RandomTeleportationState randomTeleportationState =
                new RandomTeleportationState(
                    entity,
                    teleportInterval);

            AIStateMachine stateMachine = new AIStateMachine();

            stateMachine.AddState(randomTeleportationState);

            StateMachineBrain brain =
                new StateMachineBrain(stateMachine);

            _brainsContext.SetFor(entity, brain);

            return brain;
        }

        public StateMachineBrain CreateIntelligentTeleporterBrain(
            Entity entity,
            ITargetSelector targetSelector,
            float teleportInterval)
        {
            TargetTeleportationState teleportationState =
                new TargetTeleportationState(
                    entity,
                    targetSelector,
                    _entitiesLifeContext,
                    teleportInterval);

            EmptyState recoveryState = new EmptyState();

            FuncCondition notEnoughEnergy = new FuncCondition(
                () => entity.CurrentEnergy.Value
                    < entity.MaxEnergy.Value * MinimumEnergyFraction);

            FuncCondition enoughEnergy = new FuncCondition(
                () => entity.CurrentEnergy.Value
                    >= entity.MaxEnergy.Value * MinimumEnergyFraction);

            AIStateMachine stateMachine = new AIStateMachine();

            stateMachine.AddState(teleportationState);
            stateMachine.AddState(recoveryState);

            stateMachine.AddTransition(
                teleportationState,
                recoveryState,
                notEnoughEnergy);

            stateMachine.AddTransition(
                recoveryState,
                teleportationState,
                enoughEnergy);

            StateMachineBrain brain =
                new StateMachineBrain(stateMachine);

            _brainsContext.SetFor(entity, brain);

            return brain;
        }

        public StateMachineBrain CreateManualHeroBrain(Entity entity)
        {
            PlayerInputMovementState movementState =
                new PlayerInputMovementState(
                    entity,
                    _inputService);

            AIStateMachine combatState =
                CreateManualAttackStateMachine(entity);

            FuncCondition hasMovementInput = new FuncCondition(
                () => _inputService.Direction != Vector3.zero);

            FuncCondition hasNoMovementInput = new FuncCondition(
                () => _inputService.Direction == Vector3.zero);

            AIStateMachine stateMachine = new AIStateMachine();

            stateMachine.AddState(movementState);
            stateMachine.AddState(combatState);

            stateMachine.AddTransition(
                movementState,
                combatState,
                hasNoMovementInput);

            stateMachine.AddTransition(
                combatState,
                movementState,
                hasMovementInput);

            StateMachineBrain brain =
                new StateMachineBrain(stateMachine);

            _brainsContext.SetFor(entity, brain);

            return brain;
        }

        private AIStateMachine CreateManualAttackStateMachine(Entity entity)
        {
            PlayerInputRotationState rotationState =
                new PlayerInputRotationState(
                    entity,
                    _inputService,
                    MouseRotationSensitivity);

            AttackTriggerState attackState =
                new AttackTriggerState(entity);

            ICompositeCondition canAttack = new CompositeCondition()
                .Add(entity.CanStartAttack)
                .Add(new FuncCondition(() => _inputService.AttackPressed));

            FuncCondition attackFinished = new FuncCondition(
                () => entity.InAttackProcess.Value == false);

            AIStateMachine stateMachine = new AIStateMachine();

            stateMachine.AddState(rotationState);
            stateMachine.AddState(attackState);

            stateMachine.AddTransition(
                rotationState,
                attackState,
                canAttack);

            stateMachine.AddTransition(
                attackState,
                rotationState,
                attackFinished);

            return stateMachine;
        }
    }
}