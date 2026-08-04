using System;
using UnityEngine;

namespace Veldrakor.Runtime
{
    public sealed class VeldrakorAppShellState : MonoBehaviour
    {
        [SerializeField] private AppShellMode currentMode = AppShellMode.Character;

        public AppShellMode CurrentMode => currentMode;

        public event Action<AppShellMode> ModeChanged;

        public void SetMode(AppShellMode mode)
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

