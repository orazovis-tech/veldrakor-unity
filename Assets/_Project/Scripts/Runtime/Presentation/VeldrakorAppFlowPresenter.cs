using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.UI;
using Veldrakor.Runtime.GameData;
using Veldrakor.Runtime.Localization;

namespace Veldrakor.Runtime
{
    public sealed class VeldrakorAppFlowPresenter : MonoBehaviour
    {
        [SerializeField] private VeldrakorAppFlowState state;
        [SerializeField] private Text titleText;
        [SerializeField] private Text bodyText;
        [SerializeField] private List<Button> modeButtons = new();

        public VeldrakorAppFlowState State => state;

        private void Awake()
        {
            if (state == null)
            {
                state = GetComponent<VeldrakorAppFlowState>();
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
            SetMode(AppFlowMode.Character);
        }

        public void ShowZone()
        {
            SetMode(AppFlowMode.Zone);
        }

        public void ShowCombat()
        {
            SetMode(AppFlowMode.Combat);
        }

        public void SetMode(AppFlowMode mode)
        {
            state?.SetMode(mode);
            Render(mode);
        }

        public void Configure(VeldrakorAppFlowState appFlowState, Text title, Text body, IReadOnlyList<Button> buttons)
        {
            state = appFlowState;
            titleText = title;
            bodyText = body;
            modeButtons = new List<Button>(buttons);
            Render(state != null ? state.CurrentMode : AppFlowMode.Character);
        }

        public void Render(AppFlowMode mode)
        {
            Render(mode, VeldrakorLocalization.DefaultLanguage);
        }

        public void Render(AppFlowMode mode, VeldrakorLanguage language)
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

        private static string BuildBody(AppFlowMode mode, VeldrakorLanguage language)
        {
            return mode switch
            {
                AppFlowMode.Character => BuildCharacterSummary(language),
                AppFlowMode.Zone => BuildZoneSummary(language),
                AppFlowMode.Combat => BuildCombatSummary(language),
                _ => string.Empty
            };
        }

        private static string GetTitleKey(AppFlowMode mode)
        {
            return mode switch
            {
                AppFlowMode.Character => "app.title.character",
                AppFlowMode.Zone => "app.title.zone",
                AppFlowMode.Combat => "app.title.combat",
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

