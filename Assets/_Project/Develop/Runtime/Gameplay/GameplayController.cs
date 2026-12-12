using Assets._Project.Develop.Runtime.Gameplay.EntitiesCore;
using Assets._Project.Develop.Runtime.Gameplay.Features.AI;
using Assets._Project.Develop.Runtime.Gameplay.Features.AI.States;
using Assets._Project.Develop.Runtime.Gameplay.Features.InputFeature;
using Assets._Project.Develop.Runtime.Infrastructure.DI;
using UnityEngine;

namespace Assets._Project.Develop.Runtime.Gameplay
{
    public class GameplayController : MonoBehaviour
    {
        [SerializeField, Range(0, 100)]
        private float _randomInitialEnergyPercent = 30;

        [SerializeField, Range(0, 100)]
        private float _intelligentInitialEnergyPercent = 30;

        [SerializeField]
        private float _teleportInterval = 1f;

        private EntitiesFactory _entitiesFactory;
        private BrainsFactory _brainsFactory;
        private EntitiesLifeContext _entitiesLifeContext;
        private AIBrainsContext _brainsContext;
        private IInputService _inputService;

        private DemoCommand _currentMode = DemoCommand.RandomTeleporter;

        private Entity _teleporter;
        private Entity _hero;
        private Entity _strongGhost;
        private Entity _weakGhost;

        private bool _restartPending;
        private bool _isRunning;

        private GUIStyle _labelStyle;

        public void Initialize(DIContainer container)
        {
            _entitiesFactory = container.Resolve<EntitiesFactory>();
            _brainsFactory = container.Resolve<BrainsFactory>();
            _entitiesLifeContext = container.Resolve<EntitiesLifeContext>();
            _brainsContext = container.Resolve<AIBrainsContext>();
            _inputService = container.Resolve<IInputService>();
        }

        public void Run()
        {
            SpawnCurrentMode();

            _isRunning = true;
        }

        public void UpdateDemo()
        {
            DemoCommand command = _inputService.RequestedDemoCommand;

            if (command != DemoCommand.None)
            {
                if (command != DemoCommand.Restart)
                    _currentMode = command;

                _brainsContext.Clear();
                _entitiesLifeContext.ReleaseAll();

                _teleporter = null;
                _hero = null;
                _strongGhost = null;
                _weakGhost = null;

                _restartPending = true;

                return;
            }

            if (_restartPending)
            {
                _restartPending = false;

                SpawnCurrentMode();
            }
        }

        private void SpawnCurrentMode()
        {
            switch (_currentMode)
            {
                case DemoCommand.RandomTeleporter:
                    SpawnTeleporter(false);
                    break;

                case DemoCommand.IntelligentTeleporter:
                    SpawnTeleporter(true);
                    break;

                case DemoCommand.ManualHero:
                    SpawnHero();
                    break;
            }
        }

        private void SpawnTeleporter(bool isIntelligent)
        {
            _teleporter = _entitiesFactory.CreateTeleporter(
                new Vector3(-6, 0, 0));

            _strongGhost = _entitiesFactory.CreateGhost(
                new Vector3(-6, 0, 5));

            _weakGhost = _entitiesFactory.CreateGhost(
                new Vector3(6, 0, 0));

            _weakGhost.TakeDamageRequest.Invoke(70);

            SetTestColor(_teleporter, Color.yellow);
            SetTestColor(_strongGhost, Color.blue);
            SetTestColor(_weakGhost, Color.red);

            float initialEnergyPercent = isIntelligent
                ? _intelligentInitialEnergyPercent
                : _randomInitialEnergyPercent;

            _teleporter.CurrentEnergy.Value =
                _teleporter.MaxEnergy.Value
                * initialEnergyPercent / 100f;

            if (isIntelligent)
            {
                _brainsFactory.CreateIntelligentTeleporterBrain(
                    _teleporter,
                    new LowestHealthTargetSelector(_teleporter),
                    _teleportInterval);
            }
            else
            {
                _brainsFactory.CreateRandomTeleporterBrain(
                    _teleporter,
                    _teleportInterval);
            }
        }

        private void SpawnHero()
        {
            _hero = _entitiesFactory.CreateHero(Vector3.zero);

            _strongGhost = _entitiesFactory.CreateGhost(
                new Vector3(0, 0, 5));

            SetTestColor(_hero, Color.green);
            SetTestColor(_strongGhost, Color.blue);

            _brainsFactory.CreateManualHeroBrain(_hero);
        }

        private void OnGUI()
        {
            if (_isRunning == false)
                return;

            if (_labelStyle == null)
            {
                _labelStyle = new GUIStyle(GUI.skin.label)
                {
                    fontSize = 16,
                    wordWrap = true
                };
            }

            GUILayout.BeginArea(
                new Rect(12, 12, 420, 280),
                GUI.skin.box);

            DrawText("ДЕМОНСТРАЦИЯ ДОМАШНЕГО ЗАДАНИЯ");
            DrawText("F1 — случайный Teleporter");
            DrawText("F2 — интеллектуальный Teleporter");
            DrawText("F3 — ручное управление Hero");
            DrawText("F4 — перезапуск режима");

            GUILayout.Space(10);

            if (_currentMode == DemoCommand.ManualHero)
                DrawHeroInfo();
            else
                DrawTeleporterInfo();

            GUILayout.EndArea();
        }

        private void DrawTeleporterInfo()
        {
            string mode = _currentMode == DemoCommand.RandomTeleporter
                ? "Случайная телепортация"
                : "Интеллектуальная телепортация";

            DrawText($"Режим: {mode}");

            if (_teleporter == null || _teleporter.IsInit == false)
                return;

            float energyPercent =
                _teleporter.CurrentEnergy.Value
                / _teleporter.MaxEnergy.Value * 100f;

            DrawText($"Энергия: {energyPercent:0}%");

            if (_currentMode == DemoCommand.IntelligentTeleporter)
            {
                string status = energyPercent < 40f
                    ? "Ожидание восстановления до 40%"
                    : "Телепортация разрешена";

                DrawText(status);
            }

            DrawText($"Синий Ghost: {GetHealthText(_strongGhost)}");
            DrawText($"Красный Ghost: {GetHealthText(_weakGhost)}");
        }

        private void DrawHeroInfo()
        {
            DrawText("Режим: ручное управление");
            DrawText("WASD — бег, мышь — поворот, ЛКМ — атака");

            if (_hero == null || _hero.IsInit == false)
                return;

            string status;

            if (_hero.IsDead.Value)
                status = "Погиб";
            else if (_hero.InAttackProcess.Value)
                status = "Атака";
            else if (_hero.IsMoving.Value)
                status = "Движение";
            else
                status = "Ручное наведение";

            DrawText($"Состояние: {status}");

            DrawText(
                $"Время атаки: {_hero.AttackProcessCurrentTime.Value:0.0} сек.");

            DrawText(
                $"Кулдаун: {_hero.AttackCooldownCurrentTime.Value:0.0} сек.");

            DrawText($"Здоровье Ghost: {GetHealthText(_strongGhost)}");
        }

        private string GetHealthText(Entity entity)
        {
            if (entity == null)
                return "Нет";

            if (entity.IsInit == false)
                return "Уничтожен";

            return $"{entity.CurrentHealth.Value:0}/{entity.MaxHealth.Value:0} HP";
        }

        private void DrawText(string text)
        {
            GUILayout.Label(text, _labelStyle);
        }

        private void SetTestColor(Entity entity, Color color)
        {
            Renderer[] renderers =
                entity.Rigidbody.GetComponentsInChildren<Renderer>();

            MaterialPropertyBlock properties = new();

            foreach (Renderer renderer in renderers)
            {
                renderer.GetPropertyBlock(properties);

                properties.SetColor("_BaseColor", color);
                properties.SetColor("_Color", color);

                renderer.SetPropertyBlock(properties);
            }
        }
    }
}