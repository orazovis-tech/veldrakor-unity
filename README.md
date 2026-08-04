# Veldrakor Unity

Unity port workspace for Veldrakor.

This repository is intentionally separate from `orazovis-tech/veldrakor`, which remains the React + TypeScript + Vite prototype and product/design source of truth.

## Repository Scheme

Recommended layout:

```text
orazovis-tech/veldrakor
  Existing React/Vite prototype, game design docs, product decisions.

orazovis-tech/veldrakor-unity
  Unity project and Unity-specific build/test automation.

orazovis-tech/veldrakor-unity/Tools/UnityMcp
  Project-scoped MCP server for controlled Unity Editor commands.
```

Do not create `orazovis-tech/veldrakor-unity-mcp` yet. Split MCP into its own repository only if it becomes a reusable Unity MCP toolkit for multiple projects.

## Migration Boundary

Do not copy the existing React/Vite app into this Unity project root.

Allowed to migrate intentionally:

- game terminology;
- class, zone, item, skill and quest definitions;
- combat formulas after review;
- accepted product decisions from `docs/decisions`;
- stable design docs from the React prototype.

Not migrated automatically:

- React UI components;
- Vite, npm and browser build setup;
- `localStorage` save model as a final Unity persistence design;
- current `src/` folder structure one-to-one.

## Requirements

- Unity `6000.3.18f1` recommended.
- Node.js `20+` for `Tools/UnityMcp`.
- Android Build Support in Unity Hub for Android builds.

If Unity is installed elsewhere, set:

```powershell
$env:UNITY_EDITOR_PATH="C:\Program Files\Unity\Hub\Editor\6000.3.18f1\Editor\Unity.exe"
```

## Unity Project

Open this folder in Unity Hub:

```text
veldrakor-unity
```

Main scene:

```text
Assets/_Project/Scenes/Main.unity
```

Editor menu:

```text
Veldrakor/Open Main Scene
Veldrakor/Enter Play Mode
Veldrakor/Capture Game View
Veldrakor/Build Android Development
Veldrakor/Rebuild Main Scene
```

## Architecture Boundary

`Main.unity` is structured around an application flow, not a one-file prototype.

Runtime folders:

```text
Assets/_Project/Scripts/Runtime/App/              App state and high-level flow modes
Assets/_Project/Scripts/Runtime/Presentation/     Scene/UI presenters
Assets/_Project/Scripts/Runtime/GameData/         Stable ids, values and localization keys
Assets/_Project/Scripts/Runtime/Localization/     Runtime text lookup
```

Editor folders:

```text
Assets/_Project/Scripts/Editor/SceneComposition/  Main scene composition tools
```

Unity scene hierarchy target:

```text
_Application
  Systems
    EventSystem
    AppFlow
  Presentation
    AppFlowPresenter
    UI
      MainCanvas
        RootPanel
          Navigation
            CharacterModeButton
            ZoneModeButton
            CombatModeButton
          Screens
          TextContent
            ScreenTitle
            ScreenBody
```

The point is to keep Unity objects readable for humans and keep code split by responsibility from the first playable prototype onward.

## App Flow v1

`Main.unity` contains the first Unity application flow. It is a thin navigation scaffold, not a gameplay port.

Included flow modes:

```text
Character
Zone
Combat
```

Runtime files:

```text
Assets/_Project/Scripts/Runtime/App/AppFlowMode.cs
Assets/_Project/Scripts/Runtime/App/VeldrakorAppFlowState.cs
Assets/_Project/Scripts/Runtime/Presentation/VeldrakorAppFlowPresenter.cs
```

Scene generation entry point:

```text
Assets/_Project/Scripts/Editor/SceneComposition/VeldrakorMainSceneBuilder.cs
```

## Game Data v1

The Unity port starts with a small runtime data layer. This is intentionally plain C# data, not a full content pipeline.
Stable game data stores ids, numbers and localization keys. Player-facing text goes through the runtime localization registry.

Runtime data files:

```text
Assets/_Project/Scripts/Runtime/GameData/VeldrakorClassDefinition.cs
Assets/_Project/Scripts/Runtime/GameData/VeldrakorZoneDefinition.cs
Assets/_Project/Scripts/Runtime/GameData/VeldrakorEncounterDefinition.cs
Assets/_Project/Scripts/Runtime/GameData/VeldrakorGameData.cs
```

Included starter content:

```text
Classes: warrior, mage, rogue
Zone: ashen-woods
Encounter: ashen-wolf
```

This layer exists so the App Flow can display real project entities before combat, inventory, save/load or imported React data are ported.

## Localization v1

The default language is Russian. English is included from the start so new UI and data must avoid hardcoded player-facing text.

Runtime localization files:

```text
Assets/_Project/Scripts/Runtime/Localization/VeldrakorLanguage.cs
Assets/_Project/Scripts/Runtime/Localization/VeldrakorLocalization.cs
```

Supported languages:

```text
ru - default
en
```

For this early stage, localization is a small in-code registry. Do not add Unity Localization package until there is a real authoring or import need.

Rebuild the main scene from Unity:

```text
Veldrakor/Rebuild Main Scene
```

Or from CLI:

```powershell
& $Unity -batchmode -quit -projectPath . -executeMethod Veldrakor.Editor.VeldrakorMainSceneBuilder.RebuildMainScene -logFile Logs/rebuild-main-scene.log
```

## CLI Equivalents

All MCP actions have Unity Editor or CLI equivalents. MCP is only a convenience layer.

Set a local variable first:

```powershell
$Unity="C:\Program Files\Unity\Hub\Editor\6000.3.18f1\Editor\Unity.exe"
```

Open scene:

```powershell
& $Unity -batchmode -quit -projectPath . -executeMethod Veldrakor.Editor.VeldrakorProjectTools.OpenSceneFromCli -veldrakorScene Assets/_Project/Scenes/Main.unity -logFile Logs/open-scene.log
```

Get scene hierarchy:

```powershell
& $Unity -batchmode -quit -projectPath . -executeMethod Veldrakor.Editor.VeldrakorProjectTools.GetSceneHierarchy -veldrakorOutput Tools/UnityMcp/out/scene-hierarchy.json -logFile Logs/scene-hierarchy.log
```

Get console errors:

```powershell
& $Unity -batchmode -quit -projectPath . -executeMethod Veldrakor.Editor.VeldrakorProjectTools.GetConsoleErrors -veldrakorOutput Tools/UnityMcp/out/console-errors.json -logFile Logs/console-errors.log
```

Enter Play Mode:

```powershell
& $Unity -batchmode -quit -projectPath . -executeMethod Veldrakor.Editor.VeldrakorProjectTools.EnterPlayModeFromCli -veldrakorOutput Tools/UnityMcp/out/play-mode.json -logFile Logs/play-mode.log
```

Run EditMode tests:

```powershell
& $Unity -batchmode -projectPath . -runTests -testPlatform editmode -testResults Tools/UnityMcp/out/editmode-test-results.xml -logFile Logs/editmode-tests.log
```

Capture game view:

```powershell
& $Unity -batchmode -quit -projectPath . -executeMethod Veldrakor.Editor.VeldrakorProjectTools.CaptureGameViewFromCli -veldrakorOutput Tools/UnityMcp/out/game-view.png -logFile Logs/capture-game-view.log
```

Build Android:

```powershell
& $Unity -batchmode -quit -projectPath . -executeMethod Veldrakor.Editor.VeldrakorProjectTools.BuildAndroidFromCli -veldrakorBuildOutput Builds/Android/Veldrakor.apk -veldrakorDevelopmentBuild true -veldrakorOutput Tools/UnityMcp/out/build-android.json -logFile Logs/build-android.log
```

## MCP Server

Install and build:

```powershell
cd Tools/UnityMcp
npm install
npm run build
```

Start manually:

```powershell
npm run start
```

MCP client configuration example:

```json
{
  "mcpServers": {
    "veldrakor-unity": {
      "command": "node",
      "args": [
        "C:\\Users\\User\\.codex\\.chatgpt-projects\\g-p-69f1c044e2d481918bfb3ced866af2b4\\veldrakor-unity\\Tools\\UnityMcp\\dist\\index.js"
      ],
      "env": {
        "UNITY_EDITOR_PATH": "C:\\Program Files\\Unity\\Hub\\Editor\\6000.3.18f1\\Editor\\Unity.exe"
      }
    }
  }
}
```

Exposed MCP tools:

```text
get_scene_hierarchy
get_console_errors
open_scene
enter_play_mode
run_tests
capture_game_view
build_android
```

The MCP server intentionally does not expose arbitrary shell execution, C# evaluation or unrestricted file writes.

## Connection Check

1. Open the project in Unity once so Unity imports packages and generates `Library/`.
2. Run EditMode tests through Unity or CLI.
3. Build the MCP server with `npm run build`.
4. Connect the MCP client.
5. Call `open_scene` with `Assets/_Project/Scenes/Main.unity`.
6. Call `get_scene_hierarchy` and verify JSON output contains `Main Camera`, `Veldrakor Bootstrap` and `_Application`.
7. Call `run_tests` with `EditMode`.

## Current Status

This is a minimal bootstrap, not a gameplay port.

Included:

- Unity project skeleton;
- one main scene;
- App Flow v1 with Character, Zone and Combat placeholders;
- runtime bootstrap component;
- EditMode smoke tests;
- controlled Unity Editor commands;
- project-scoped MCP server.

Not included yet:

- imported gameplay from the React prototype;
- real RPG/combat scene;
- Android signing;
- CI workflow;
- remote GitHub repository creation.
