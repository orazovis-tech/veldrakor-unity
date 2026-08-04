using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.UI;
using Veldrakor.Runtime.GameData;
using Veldrakor.Runtime.Localization;

namespace Veldrakor.Runtime
{
    public sealed class VeldrakorAppShellController : MonoBehaviour
    {
        [SerializeField] private VeldrakorAppShellState state;
        [SerializeField] private Text titleText;
        [SerializeField] private Text bodyText;
        [SerializeField] private List<Button> modeButtons = new();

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
            Render(mode, VeldrakorLocalization.DefaultLanguage);
        }

        public void Render(AppShellMode mode, VeldrakorLanguage language)
        {
            if (titleText != null)
            {
                titleText.text = VeldrakorLocalization.Text(GetTitleKey(mode), language);
            }

            if (bodyText != null)
            {
                bodyText.text = BuildBody(mode, language);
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

        private static string BuildBody(AppShellMode mode, VeldrakorLanguage language)
        {
            return mode switch
            {
                AppShellMode.Character => BuildCharacterSummary(language),
                AppShellMode.Zone => BuildZoneSummary(language),
                AppShellMode.Combat => BuildCombatSummary(language),
                _ => string.Empty
            };
        }

        private static string GetTitleKey(AppShellMode mode)
        {
            return mode switch
            {
                AppShellMode.Character => "app.title.character",
                AppShellMode.Zone => "app.title.zone",
                AppShellMode.Combat => "app.title.combat",
                _ => "app.title.character"
            };
        }

        private static string BuildCharacterSummary(VeldrakorLanguage language)
        {
            var classes = string.Join(", ", VeldrakorGameData.Classes.Select(definition =>
                $"{VeldrakorLocalization.Text(definition.NameKey, language)} ({VeldrakorLocalization.Text(definition.RoleKey, language)})"));
            return $"{VeldrakorLocalization.Text("app.character.prefix", language)}: {classes}.";
        }

        private static string BuildZoneSummary(VeldrakorLanguage language)
        {
            var zone = VeldrakorGameData.StarterZone;
            return $"{VeldrakorLocalization.Text(zone.NameKey, language)}, {VeldrakorLocalization.Text("app.zone.level", language)} {zone.RecommendedLevel}: {VeldrakorLocalization.Text(zone.SummaryKey, language)}";
        }

        private static string BuildCombatSummary(VeldrakorLanguage language)
        {
            var encounter = VeldrakorGameData.StarterEncounter;
            return $"{VeldrakorLocalization.Text(encounter.NameKey, language)}: {VeldrakorLocalization.Text(encounter.EnemyNameKey, language)}, {VeldrakorLocalization.Text("app.zone.level", language)} {encounter.EnemyLevel}. {VeldrakorLocalization.Text(encounter.SummaryKey, language)}";
        }
    }
}

