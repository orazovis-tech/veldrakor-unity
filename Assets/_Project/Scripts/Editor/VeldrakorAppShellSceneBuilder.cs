using System.IO;
using UnityEditor;
using UnityEditor.Events;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using Veldrakor.Runtime;

namespace Veldrakor.Editor
{
    public static class VeldrakorAppShellSceneBuilder
    {
        private const string ScenePath = "Assets/_Project/Scenes/Main.unity";
        private const string ShellRootName = "Veldrakor App Shell";

        [MenuItem("Veldrakor/Rebuild App Shell Scene")]
        public static void RebuildAppShellScene()
        {
            EditorSceneManager.OpenScene(ScenePath, OpenSceneMode.Single);

            RemoveExistingShell();
            EnsureEventSystem();

            var shellRoot = new GameObject(ShellRootName);
            var state = shellRoot.AddComponent<VeldrakorAppShellState>();
            var controller = shellRoot.AddComponent<VeldrakorAppShellController>();

            var canvas = CreateCanvas(shellRoot.transform);
            var panel = CreatePanel(canvas.transform);
            var title = CreateText(panel.transform, "Title", "Велдракор - Персонаж", 30, TextAnchor.MiddleLeft);
            var body = CreateText(panel.transform, "Body", "Стартовые классы: Воин (Передняя линия), Маг (Заклинатель), Разбойник (Налетчик).", 18, TextAnchor.UpperLeft);

            SetRect(title.rectTransform, new Vector2(0.5f, 1f), new Vector2(0.5f, 1f), new Vector2(0, -44), new Vector2(1040, 54));
            SetRect(body.rectTransform, new Vector2(0.5f, 1f), new Vector2(0.5f, 1f), new Vector2(0, -124), new Vector2(1040, 90));

            var characterButton = CreateModeButton(panel.transform, "Character Button", "Character", new Vector2(-260, 62));
            var zoneButton = CreateModeButton(panel.transform, "Zone Button", "Zone", new Vector2(0, 62));
            var combatButton = CreateModeButton(panel.transform, "Combat Button", "Combat", new Vector2(260, 62));

            UnityEventTools.AddPersistentListener(characterButton.onClick, controller.ShowCharacter);
            UnityEventTools.AddPersistentListener(zoneButton.onClick, controller.ShowZone);
            UnityEventTools.AddPersistentListener(combatButton.onClick, controller.ShowCombat);

            controller.Configure(state, title, body, new[] { characterButton, zoneButton, combatButton });

            EditorSceneManager.MarkSceneDirty(SceneManager.GetActiveScene());
            EditorSceneManager.SaveScene(SceneManager.GetActiveScene(), ScenePath);
            AssetDatabase.SaveAssets();
        }

        private static void RemoveExistingShell()
        {
            var existingShell = GameObject.Find(ShellRootName);
            if (existingShell != null)
            {
                Object.DestroyImmediate(existingShell);
            }
        }

        private static void EnsureEventSystem()
        {
            if (Object.FindFirstObjectByType<EventSystem>() != null)
            {
                return;
            }

            var eventSystem = new GameObject("EventSystem");
            eventSystem.AddComponent<EventSystem>();
            eventSystem.AddComponent<StandaloneInputModule>();
        }

        private static Canvas CreateCanvas(Transform parent)
        {
            var canvasObject = new GameObject("App Shell Canvas");
            canvasObject.transform.SetParent(parent, false);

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
            var panelObject = new GameObject("App Shell Panel");
            panelObject.transform.SetParent(parent, false);

            var panel = panelObject.AddComponent<Image>();
            panel.color = new Color(0.075f, 0.086f, 0.102f, 0.96f);
            SetRect(panel.rectTransform, new Vector2(0, 0), new Vector2(1, 1), Vector2.zero, Vector2.zero);
            return panel;
        }

        private static Text CreateText(Transform parent, string name, string value, int fontSize, TextAnchor alignment)
        {
            var textObject = new GameObject(name);
            textObject.transform.SetParent(parent, false);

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
            var buttonObject = new GameObject(name);
            buttonObject.transform.SetParent(parent, false);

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

