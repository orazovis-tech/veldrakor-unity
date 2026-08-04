import { McpServer } from "@modelcontextprotocol/sdk/server/mcp.js";
import { StdioServerTransport } from "@modelcontextprotocol/sdk/server/stdio.js";
import { z } from "zod";
import { spawn } from "node:child_process";
import { mkdir, readFile } from "node:fs/promises";
import path from "node:path";
import { fileURLToPath } from "node:url";

const __filename = fileURLToPath(import.meta.url);
const __dirname = path.dirname(__filename);
const mcpRoot = path.resolve(__dirname, "..");
const projectRoot = path.resolve(mcpRoot, "..", "..");
const defaultUnityPath = "C:\\Program Files\\Unity\\Hub\\Editor\\6000.3.18f1\\Editor\\Unity.exe";
const unityPath = process.env.UNITY_EDITOR_PATH ?? defaultUnityPath;
const outputRoot = path.join(mcpRoot, "out");
const mainScene = "Assets/_Project/Scenes/Main.unity";

const server = new McpServer({
  name: "veldrakor-unity-mcp",
  version: "0.1.0"
});

server.tool("get_scene_hierarchy", {}, async () => {
  const outputPath = path.join(outputRoot, "scene-hierarchy.json");
  await runUnityMethod("Veldrakor.Editor.VeldrakorProjectTools.GetSceneHierarchy", [
    "-veldrakorOutput",
    outputPath
  ]);
  return jsonFileResult(outputPath);
});

server.tool("get_console_errors", {}, async () => {
  const outputPath = path.join(outputRoot, "console-errors.json");
  await runUnityMethod("Veldrakor.Editor.VeldrakorProjectTools.GetConsoleErrors", [
    "-veldrakorOutput",
    outputPath
  ]);
  return jsonFileResult(outputPath);
});

server.tool("open_scene", {
  scenePath: z.string().default(mainScene)
}, async ({ scenePath }) => {
  assertProjectRelativePath(scenePath);
  const outputPath = path.join(outputRoot, "open-scene.json");
  await runUnityMethod("Veldrakor.Editor.VeldrakorProjectTools.OpenSceneFromCli", [
    "-veldrakorScene",
    scenePath,
    "-veldrakorOutput",
    outputPath
  ]);
  return jsonFileResult(outputPath);
});

server.tool("enter_play_mode", {}, async () => {
  const outputPath = path.join(outputRoot, "play-mode.json");
  await runUnityMethod("Veldrakor.Editor.VeldrakorProjectTools.EnterPlayModeFromCli", [
    "-veldrakorOutput",
    outputPath
  ]);
  return jsonFileResult(outputPath);
});

server.tool("run_tests", {
  testPlatform: z.enum(["EditMode", "PlayMode"]).default("EditMode")
}, async ({ testPlatform }) => {
  const unityTestPlatform = testPlatform.toLowerCase();
  const resultPath = path.join(outputRoot, `${unityTestPlatform}-test-results.xml`);
  await runUnity([
    "-batchmode",
    "-projectPath",
    projectRoot,
    "-runTests",
    "-testPlatform",
    unityTestPlatform,
    "-testResults",
    resultPath,
    "-logFile",
    path.join(outputRoot, `${unityTestPlatform}-tests.log`)
  ]);
  return textResult(`Unity ${testPlatform} tests completed. Results: ${resultPath}`);
});

server.tool("capture_game_view", {}, async () => {
  const outputPath = path.join(outputRoot, "game-view.png");
  await runUnityMethod("Veldrakor.Editor.VeldrakorProjectTools.CaptureGameViewFromCli", [
    "-veldrakorOutput",
    outputPath
  ]);
  return textResult(`Game view captured: ${outputPath}`);
});

server.tool("build_android", {
  outputPath: z.string().default("Builds/Android/Veldrakor.apk"),
  developmentBuild: z.boolean().default(true)
}, async ({ outputPath, developmentBuild }) => {
  assertProjectRelativePath(outputPath);
  const resultPath = path.join(outputRoot, "build-android.json");
  await runUnityMethod("Veldrakor.Editor.VeldrakorProjectTools.BuildAndroidFromCli", [
    "-veldrakorBuildOutput",
    outputPath,
    "-veldrakorDevelopmentBuild",
    String(developmentBuild),
    "-veldrakorOutput",
    resultPath
  ]);
  return jsonFileResult(resultPath);
});

await mkdir(outputRoot, { recursive: true });
await server.connect(new StdioServerTransport());

async function runUnityMethod(methodName: string, extraArgs: string[]) {
  await runUnity([
    "-batchmode",
    "-quit",
    "-projectPath",
    projectRoot,
    "-executeMethod",
    methodName,
    "-logFile",
    path.join(outputRoot, `${methodName.split(".").pop()}.log`),
    ...extraArgs
  ]);
}

async function runUnity(args: string[]) {
  await mkdir(outputRoot, { recursive: true });

  await new Promise<void>((resolve, reject) => {
    const child = spawn(unityPath, args, {
      cwd: projectRoot,
      stdio: ["ignore", "pipe", "pipe"],
      windowsHide: true
    });

    let stderr = "";
    child.stderr.on("data", chunk => {
      stderr += chunk.toString();
    });

    child.on("error", reject);
    child.on("close", code => {
      if (code === 0) {
        resolve();
        return;
      }

      reject(new Error(`Unity exited with code ${code}. ${stderr}`));
    });
  });
}

function assertProjectRelativePath(inputPath: string) {
  if (path.isAbsolute(inputPath)) {
    throw new Error("Use a project-relative path, not an absolute path.");
  }

  const resolved = path.resolve(projectRoot, inputPath);
  if (!resolved.startsWith(projectRoot + path.sep)) {
    throw new Error("Path must stay inside the Unity project.");
  }
}

async function jsonFileResult(filePath: string) {
  const content = await readFile(filePath, "utf8");
  return {
    content: [
      {
        type: "text" as const,
        text: content
      }
    ]
  };
}

function textResult(text: string) {
  return {
    content: [
      {
        type: "text" as const,
        text
      }
    ]
  };
}
