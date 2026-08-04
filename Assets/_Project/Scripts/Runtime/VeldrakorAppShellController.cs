using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace Veldrakor.Runtime
{
    public sealed class VeldrakorAppShellController : MonoBehaviour
    {
        [SerializeField] private VeldrakorAppShellState state;
        [SerializeField] private Text titleText;
        [SerializeField] private Text bodyText;
        [SerializeField] private List<Button> modeButtons = new();

        private static readonly Dictionary<AppShellMode, string> BodyByMode = new()
        {
            { AppShellMode.Character, "Character foundation: class, level and equipment summary will live here." },
            { AppShellMode.Zone, "Zone foundation: selected area, enemies and next goal will live here." },
            { AppShellMode.Combat, "Combat foundation: encounter state and player actions will live here." }
        };

        public VeldrakorAppShellState State => state;

        private void Awake()
        {
            if (state == null)
            {
                state = GetComponent<VeldrakorAppShellState>();
            }

            if (state != null)
            {
                state.ModeChanged += Render;
                Render(state.CurrentMode);
            }
        }

        private void OnDestroy()
        {
            if (state != null)
            {
                state.ModeChanged -= Render;
            }
        }

        public void ShowCharacter()
        {
            SetMode(AppShellMode.Character);
        }

        public void ShowZone()
        {
            SetMode(AppShellMode.Zone);
        }

        public void ShowCombat()
        {
            SetMode(AppShellMode.Combat);
        }

        public void SetMode(AppShellMode mode)
        {
            state?.SetMode(mode);
            Render(mode);
        }

        public void Configure(VeldrakorAppShellState shellState, Text title, Text body, IReadOnlyList<Button> buttons)
        {
            state = shellState;
            titleText = title;
            bodyText = body;
            modeButtons = new List<Button>(buttons);
            Render(state != null ? state.CurrentMode : AppShellMode.Character);
        }

        public void Render(AppShellMode mode)
        {
            if (titleText != null)
            {
                titleText.text = $"Veldrakor - {mode}";
            }

            if (bodyText != null)
            {
                bodyText.text = BodyByMode[mode];
            }

            for (var index = 0; index < modeButtons.Count; index++)
            {
                var colors = modeButtons[index].colors;
                colors.normalColor = index == (int)mode
                    ? new Color(0.72f, 0.78f, 0.88f, 1f)
                    : new Color(0.24f, 0.27f, 0.32f, 1f);
                colors.highlightedColor = new Color(0.52f, 0.58f, 0.68f, 1f);
                modeButtons[index].colors = colors;
            }
        }
    }
}

