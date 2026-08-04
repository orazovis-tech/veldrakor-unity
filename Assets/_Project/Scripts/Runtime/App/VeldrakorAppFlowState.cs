using System;
using UnityEngine;

namespace Veldrakor.Runtime
{
    public sealed class VeldrakorAppFlowState : MonoBehaviour
    {
        [SerializeField] private AppFlowMode currentMode = AppFlowMode.Character;

        public AppFlowMode CurrentMode => currentMode;

        public event Action<AppFlowMode> ModeChanged;

        public void SetMode(AppFlowMode mode)
        {
            if (currentMode == mode)
            {
                return;
            }

            currentMode = mode;
            ModeChanged?.Invoke(currentMode);
        }
    }
}

