using UnityEngine;

namespace Assets._Project.Develop.Runtime.Gameplay.Features.InputFeature
{
    public class DesktopInput : IInputService
    {
        private const string HorizontalAxisName = "Horizontal";
        private const string VerticalAxisName = "Vertical";
        private const string MouseXAxisName = "Mouse X";

        private const int AttackMouseButton = 0;

        public bool IsEnabled { get; set; } = true;

        public Vector3 Direction
        {
            get
            {
                if (IsEnabled == false)
                    return Vector3.zero;

                return new Vector3(
                    Input.GetAxisRaw(HorizontalAxisName),
                    0,
                    Input.GetAxisRaw(VerticalAxisName));
            }
        }

        public float MouseDeltaX
            => IsEnabled ? Input.GetAxisRaw(MouseXAxisName) : 0;

        public bool AttackPressed
            => IsEnabled && Input.GetMouseButtonDown(AttackMouseButton);

        public DemoCommand RequestedDemoCommand
        {
            get
            {
                if (IsEnabled == false)
                    return DemoCommand.None;

                if (Input.GetKeyDown(KeyCode.F1))
                    return DemoCommand.RandomTeleporter;

                if (Input.GetKeyDown(KeyCode.F2))
                    return DemoCommand.IntelligentTeleporter;

                if (Input.GetKeyDown(KeyCode.F3))
                    return DemoCommand.ManualHero;

                if (Input.GetKeyDown(KeyCode.F4))
                    return DemoCommand.Restart;

                return DemoCommand.None;
            }
        }
    }
}