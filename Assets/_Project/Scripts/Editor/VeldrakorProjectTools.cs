using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Text;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace Veldrakor.Editor
{
    public static class VeldrakorProjectTools
    {
        private const string DefaultScenePath = "Assets/_Project/Scenes/Main.unity";
        private const string DefaultOutputDirectory = "Tools/UnityMcp/out";

        [MenuItem("Veldrakor/Open Main Scene")]
        public static void OpenMainScene()
        {
            OpenScene(DefaultScenePath);
        }

        [MenuItem("Veldrakor/Enter Play Mode")]
        public static void EnterPlayModeFromMenu()
        {
            EditorApplication.isPlaying = true;
        }

        [MenuItem("Veldrakor/Capture Game View")]
        public static void CaptureGameViewFromMenu()
        {
            CaptureGameView(Path.Combine(DefaultOutputDirectory, "game-view.png"));
        }

        [MenuItem("Veldrakor/Build Android Development")]
        public static void BuildAndroidFromMenu()
        {
            BuildAndroid("Builds/Android/Veldrakor.apk", true);
        }

        public static void GetSceneHierarchy()
        {
            EnsureMainSceneLoaded();
            WriteJson(GetOutputPath("scene-hierarchy.json"), BuildHierarchyJson());
        }

        public static void GetConsoleErrors()
        {
            WriteJson(GetOutputPath("console-errors.json"), BuildConsoleErrorsJson());
        }

        public static void OpenSceneFromCli()
        {
            OpenScene(GetArgument("-veldrakorScene") ?? DefaultScenePath);
        }

        public static void EnterPlayModeFromCli()
        {
            EditorApplication.isPlaying = true;
            WriteJson(GetOutputPath("play-mode.json"), "{\"entered\":true}");
        }

        public static void CaptureGameViewFromCli()
        {
            CaptureGameView(GetOutputPath("game-view.png"));
        }

        public static void BuildAndroidFromCli()
        {
            var outputPath = GetArgument("-veldrakorBuildOutput") ?? "Builds/Android/Veldrakor.apk";
            var development = string.Equals(GetArgument("-veldrakorDevelopmentBuild"), "true", StringComparison.OrdinalIgnoreCase);
            BuildAndroid(outputPath, development);
        }

        private static void OpenScene(string scenePath)
        {
            if (!File.Exists(scenePath))
            {
                throw new FileNotFoundException("Scene file was not found.", scenePath);
            }

            EditorSceneManager.OpenScene(scenePath, OpenSceneMode.Single);
            WriteJson(GetOutputPath("open-scene.json"), "{\"opened\":\"" + EscapeJson(scenePath) + "\"}");
        }

        private static void CaptureGameView(string outputPath)
        {
            EnsureMainSceneLoaded();

            var camera = Camera.main ?? UnityEngine.Object.FindFirstObjectByType<Camera>();
            if (camera == null)
            {
                throw new InvalidOperationException("No camera found for game view capture.");
            }

            Directory.CreateDirectory(Path.GetDirectoryName(outputPath) ?? ".");

            var renderTexture = new RenderTexture(1280, 720, 24);
            var previousTarget = camera.targetTexture;
            var previousActive = RenderTexture.active;

            camera.targetTexture = renderTexture;
            RenderTexture.active = renderTexture;
            camera.Render();

            var texture = new Texture2D(renderTexture.width, renderTexture.height, TextureFormat.RGB24, false);
            texture.ReadPixels(new Rect(0, 0, renderTexture.width, renderTexture.height), 0, 0);
            texture.Apply();

            File.WriteAllBytes(outputPath, texture.EncodeToPNG());

            camera.targetTexture = previousTarget;
            RenderTexture.active = previousActive;
            UnityEngine.Object.DestroyImmediate(texture);
            UnityEngine.Object.DestroyImmediate(renderTexture);

            WriteJson(GetOutputPath("capture-game-view.json"), "{\"path\":\"" + EscapeJson(outputPath) + "\"}");
        }

        private static void BuildAndroid(string outputPath, bool development)
        {
            EnsureMainSceneLoaded();
            Directory.CreateDirectory(Path.GetDirectoryName(outputPath) ?? ".");

            var options = development ? BuildOptions.Development : BuildOptions.None;
            var report = BuildPipeline.BuildPlayer(new[]
            {
                DefaultScenePath
            }, outputPath, BuildTarget.Android, options);

            var summary = report.summary;
            var json = "{"
                + "\"result\":\"" + EscapeJson(summary.result.ToString()) + "\","
                + "\"outputPath\":\"" + EscapeJson(summary.outputPath) + "\","
                + "\"totalErrors\":" + summary.totalErrors + ","
                + "\"totalWarnings\":" + summary.totalWarnings
                + "}";
            WriteJson(GetOutputPath("build-android.json"), json);

            if (summary.totalErrors > 0)
            {
                throw new InvalidOperationException("Android build failed with " + summary.totalErrors + " errors.");
            }
        }

        private static string BuildHierarchyJson()
        {
            var scene = SceneManager.GetActiveScene();
            var roots = scene.GetRootGameObjects().Select(SerializeGameObject);
            return "{"
                + "\"scene\":\"" + EscapeJson(scene.path) + "\","
                + "\"roots\":[" + string.Join(",", roots) + "]"
                + "}";
        }

        private static void EnsureMainSceneLoaded()
        {
            var activeScene = SceneManager.GetActiveScene();
            if (activeScene.IsValid() && activeScene.path == DefaultScenePath)
            {
                return;
            }

            OpenScene(DefaultScenePath);
        }

        private static string SerializeGameObject(GameObject gameObject)
        {
            var components = gameObject.GetComponents<Component>()
                .Where(component => component != null)
                .Select(component => "\"" + EscapeJson(component.GetType().Name) + "\"");

            var children = new List<string>();
            for (var index = 0; index < gameObject.transform.childCount; index++)
            {
                children.Add(SerializeGameObject(gameObject.transform.GetChild(index).gameObject));
            }

            return "{"
                + "\"name\":\"" + EscapeJson(gameObject.name) + "\","
                + "\"active\":" + (gameObject.activeSelf ? "true" : "false") + ","
                + "\"components\":[" + string.Join(",", components) + "],"
                + "\"children\":[" + string.Join(",", children) + "]"
                + "}";
        }

        private static string BuildConsoleErrorsJson()
        {
            var entries = ReadConsoleEntries()
                .Where(entry => entry.Type.IndexOf("Error", StringComparison.OrdinalIgnoreCase) >= 0
                    || entry.Type.IndexOf("Exception", StringComparison.OrdinalIgnoreCase) >= 0)
                .Select(entry => "{"
                    + "\"type\":\"" + EscapeJson(entry.Type) + "\","
                    + "\"message\":\"" + EscapeJson(entry.Message) + "\","
                    + "\"file\":\"" + EscapeJson(entry.File) + "\","
                    + "\"line\":" + entry.Line
                    + "}");

            return "{\"errors\":[" + string.Join(",", entries) + "]}";
        }

        private static IEnumerable<ConsoleEntry> ReadConsoleEntries()
        {
            var logEntriesType = Type.GetType("UnityEditor.LogEntries,UnityEditor");
            var logEntryType = Type.GetType("UnityEditor.LogEntry,UnityEditor");
            if (logEntriesType == null || logEntryType == null)
            {
                return Array.Empty<ConsoleEntry>();
            }

            var startGettingEntries = logEntriesType.GetMethod("StartGettingEntries", BindingFlags.Static | BindingFlags.Public | BindingFlags.NonPublic);
            var endGettingEntries = logEntriesType.GetMethod("EndGettingEntries", BindingFlags.Static | BindingFlags.Public | BindingFlags.NonPublic);
            var getCount = logEntriesType.GetMethod("GetCount", BindingFlags.Static | BindingFlags.Public | BindingFlags.NonPublic);
            var getEntry = logEntriesType.GetMethod("GetEntryInternal", BindingFlags.Static | BindingFlags.Public | BindingFlags.NonPublic);
            if (startGettingEntries == null || endGettingEntries == null || getCount == null || getEntry == null)
            {
                return Array.Empty<ConsoleEntry>();
            }

            var result = new List<ConsoleEntry>();
            var entry = Activator.CreateInstance(logEntryType);

            startGettingEntries.Invoke(null, null);
            var count = (int)getCount.Invoke(null, null);
            for (var index = 0; index < count; index++)
            {
                getEntry.Invoke(null, new[] { index, entry });
                result.Add(new ConsoleEntry
                {
                    Message = ReadStringField(logEntryType, entry, "message"),
                    File = ReadStringField(logEntryType, entry, "file"),
                    Line = ReadIntField(logEntryType, entry, "line"),
                    Type = ReadStringField(logEntryType, entry, "mode")
                });
            }
            endGettingEntries.Invoke(null, null);

            return result;
        }

        private static string ReadStringField(Type type, object instance, string fieldName)
        {
            return type.GetField(fieldName)?.GetValue(instance)?.ToString() ?? string.Empty;
        }

        private static int ReadIntField(Type type, object instance, string fieldName)
        {
            var value = type.GetField(fieldName)?.GetValue(instance);
            return value is int intValue ? intValue : 0;
        }

        private static string GetOutputPath(string fallbackName)
        {
            return GetArgument("-veldrakorOutput") ?? Path.Combine(DefaultOutputDirectory, fallbackName);
        }

        private static string GetArgument(string name)
        {
            var args = Environment.GetCommandLineArgs();
            for (var index = 0; index < args.Length - 1; index++)
            {
                if (string.Equals(args[index], name, StringComparison.OrdinalIgnoreCase))
                {
                    return args[index + 1];
                }
            }

            return null;
        }

        private static void WriteJson(string outputPath, string json)
        {
            Directory.CreateDirectory(Path.GetDirectoryName(outputPath) ?? ".");
            File.WriteAllText(outputPath, json, new UTF8Encoding(false));
            Debug.Log("Veldrakor output written: " + outputPath);
        }

        private static string EscapeJson(string value)
        {
            return value
                .Replace("\\", "\\\\")
                .Replace("\"", "\\\"")
                .Replace("\r", "\\r")
                .Replace("\n", "\\n");
        }

        private sealed class ConsoleEntry
        {
            public string Type;
            public string Message;
            public string File;
            public int Line;
        }
    }
}
