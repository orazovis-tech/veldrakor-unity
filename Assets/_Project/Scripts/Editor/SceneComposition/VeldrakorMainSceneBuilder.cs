using UnityEditor;
using UnityEditor.Events;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using Veldrakor.Runtime;
using Veldrakor.Runtime.Localization;

namespace Veldrakor.Editor
{
    public static class VeldrakorMainSceneBuilder
    {
        private const string ScenePath = "Assets/_Project/Scenes/Main.unity";
        private const string ApplicationRootName = "_Application";

        [MenuItem("Veldrakor/Rebuild Main Scene")]
        public static void RebuildMainScene()
        {
            EditorSceneManager.OpenScene(ScenePath, OpenSceneMode.Single);

            RemoveExistingApplicationRoot();

            var applicationRoot = CreateEmpty(ApplicationRootName);
            var systemsRoot = CreateEmpty("Systems", applicationRoot.transform);
            var presentationRoot = CreateEmpty("Presentation", applicationRoot.transform);
            var uiRoot = CreateEmpty("UI", presentationRoot.transform);
            var navigationRoot = CreateEmpty("Navigation", uiRoot.transform);
            var screensRoot = CreateEmpty("Screens", uiRoot.transform);
            var textContentRoot = CreateEmpty("TextContent", uiRoot.transform);

            EnsureEventSystem(systemsRoot.transform);

            var appFlowObject = CreateEmpty("AppFlow", systemsRoot.transform);
            var state = appFlowObject.AddComponent<VeldrakorAppFlowState>();

            var presenterObject = CreateEmpty("AppFlowPresenter", presentationRoot.transform);
            var presenter = presenterObject.AddComponent<VeldrakorAppFlowPresenter>();

            var canvas = CreateCanvas(uiRoot.transform);
            var panel = CreatePanel(canvas.transform);
            panel.gameObject.name = "RootPanel";

            navigationRoot.transform.SetParent(panel.transform, false);
            screensRoot.transform.SetParent(panel.transform, false);
            textContentRoot.transform.SetParent(panel.transform, false);

            var title = CreateText(textContentRoot.transform, "ScreenTitle", VeldrakorLocalization.Text("app.title.character"), 30, TextAnchor.MiddleLeft);
            var body = CreateText(textContentRoot.transform, "ScreenBody", string.Empty, 18, TextAnchor.UpperLeft);

            SetRect(title.rectTransform, new Vector2(0.5f, 1f), new Vector2(0.5f, 1f), new Vector2(0, -44), new Vector2(1040, 54));
            SetRect(body.rectTransform, new Vector2(0.5f, 1f), new Vector2(0.5f, 1f), new Vector2(0, -124), new Vector2(1040, 90));

            var characterButton = CreateModeButton(navigationRoot.transform, "CharacterModeButton", VeldrakorLocalization.Text("navigation.character"), new Vector2(-260, 62));
            var zoneButton = CreateModeButton(navigationRoot.transform, "ZoneModeButton", VeldrakorLocalization.Text("navigation.zone"), new Vector2(0, 62));
            var combatButton = CreateModeButton(navigationRoot.transform, "CombatModeButton", VeldrakorLocalization.Text("navigation.combat"), new Vector2(260, 62));

            UnityEventTools.AddPersistentListener(characterButton.onClick, presenter.ShowCharacter);
            UnityEventTools.AddPersistentListener(zoneButton.onClick, presenter.ShowZone);
            UnityEventTools.AddPersistentListener(combatButton.onClick, presenter.ShowCombat);

            presenter.Configure(state, title, body, new[] { characterButton, zoneButton, combatButton });

            EditorSceneManager.MarkSceneDirty(SceneManager.GetActiveScene());
            EditorSceneManager.SaveScene(SceneManager.GetActiveScene(), ScenePath);
            AssetDatabase.SaveAssets();
        }

        private static void RemoveExistingApplicationRoot()
        {
            var existingRoot = GameObject.Find(ApplicationRootName);
            if (existingRoot != null)
            {
                Object.DestroyImmediate(existingRoot);
            }

            var legacyRoot = GameObject.Find("Veldrakor App Shell");
            if (legacyRoot != null)
            {
                Object.DestroyImmediate(legacyRoot);
            }
        }

        private static GameObject CreateEmpty(string name, Transform parent = null)
        {
            var gameObject = new GameObject(name);
            if (parent != null)
            {
                gameObject.transform.SetParent(parent, false);
            }

            return gameObject;
        }

        private static void EnsureEventSystem(Transform parent)
        {
            var eventSystem = Object.FindFirstObjectByType<EventSystem>();
            if (eventSystem == null)
            {
                var eventSystemObject = CreateEmpty("EventSystem", parent);
                eventSystemObject.AddComponent<EventSystem>();
                eventSystemObject.AddComponent<StandaloneInputModule>();
                return;
            }

            eventSystem.transform.SetParent(parent, false);
            eventSystem.gameObject.name = "EventSystem";
        }

        private static Canvas CreateCanvas(Transform parent)
        {
            var canvasObject = CreateEmpty("MainCanvas", parent);
            var canvas = canvasObject.AddComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;

            var scaler = canvasObject.AddComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1280, 720);
            scaler.matchWidthOrHeight = 0.5f;

            canvasObject.AddComponent<GraphicRaycaster>();
            return canvas;
        }

        private static Image CreatePanel(Transform parent)
        {
            var panelObject = CreateEmpty("Panel", parent);
            var panel = panelObject.AddComponent<Image>();
            panel.color = new Color(0.075f, 0.086f, 0.102f, 0.96f);
            SetRect(panel.rectTransform, new Vector2(0, 0), new Vector2(1, 1), Vector2.zero, Vector2.zero);
            return panel;
        }

        private static Text CreateText(Transform parent, string name, string value, int fontSize, TextAnchor alignment)
        {
            var textObject = CreateEmpty(name, parent);
            var text = textObject.AddComponent<Text>();
            text.text = value;
            text.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
            text.fontSize = fontSize;
            text.alignment = alignment;
            text.color = new Color(0.91f, 0.93f, 0.96f, 1f);
            text.horizontalOverflow = HorizontalWrapMode.Wrap;
            text.verticalOverflow = VerticalWrapMode.Truncate;
            return text;
        }

        private static Button CreateModeButton(Transform parent, string name, string label, Vector2 position)
        {
            var buttonObject = CreateEmpty(name, parent);
            var image = buttonObject.AddComponent<Image>();
            image.color = new Color(0.24f, 0.27f, 0.32f, 1f);

            var button = buttonObject.AddComponent<Button>();
            SetRect(image.rectTransform, new Vector2(0.5f, 0), new Vector2(0.5f, 0), position, new Vector2(220, 56));

            var labelText = CreateText(buttonObject.transform, "Label", label, 18, TextAnchor.MiddleCenter);
            labelText.color = Color.white;
            SetRect(labelText.rectTransform, Vector2.zero, Vector2.one, Vector2.zero, Vector2.zero);

            return button;
        }

        private static void SetRect(RectTransform rectTransform, Vector2 anchorMin, Vector2 anchorMax, Vector2 anchoredPosition, Vector2 sizeDelta)
        {
            rectTransform.anchorMin = anchorMin;
            rectTransform.anchorMax = anchorMax;
            rectTransform.anchoredPosition = anchoredPosition;
            rectTransform.sizeDelta = sizeDelta;
        }
    }
}
