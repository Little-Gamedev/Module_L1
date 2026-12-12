using UnityEngine;

namespace Assets._Project.Develop.Runtime.Gameplay.Features.InputFeature
{
    public interface IInputService
    {
        bool IsEnabled { get; set; }

        Vector3 Direction { get; }

        float MouseDeltaX { get; }

        bool AttackPressed { get; }

        DemoCommand RequestedDemoCommand { get; }
    }
}