# Using MCP for Unity on Unity 2018.4 and 2019.4

The package compiles and runs on **Unity 2019.4 LTS** (verified on 2019.4.30f1) and **Unity 2018.4 LTS** (verified on 2018.4.32f1, with the reduced feature set listed below), as well as 2021.3 → 6.x. Both were tested with Mono and the built-in render pipeline. Nothing about newer versions changed: version-specific code sits behind `#if UNITY_*_OR_NEWER` or in the `Unity*Compat.cs` shims, and the C# 8/9 syntax the package used to rely on was rewritten to plain C# 7.3 (which every Unity version accepts).

## Install into a 2019.4 / 2018.4 project

1. Open **Window → Package Manager → + → Add package from git URL** and use
   `https://github.com/CoplayDev/unity-mcp.git?path=/MCPForUnity#main`
   (or, for a local checkout, add `"com.coplaydev.unity-mcp": "file:<absolute path>/MCPForUnity"` to `Packages/manifest.json`).
   Package Manager pulls in the one dependency it needs, `com.unity.nuget.newtonsoft-json` 3.0.2. The Unity Test Framework (`com.unity.test-framework`) is optional: when it is in the project (Unity 2019.2+) the `run_tests` / `get_tests` tools work, otherwise they return a clear error.
2. Recommended: **Edit → Project Settings → Player → Other Settings → Api Compatibility Level = .NET 4.x** (the default for most 2019.4 projects). With *.NET Standard 2.0* the package still compiles, but `execute_code` loses its CodeDom compiler (see below).
   **On 2018.4 this step is required:** set **Scripting Runtime Version = .NET 4.x Equivalent** (Other Settings → Configuration; a 2018.4 project defaults to .NET 3.5, which cannot compile C# 7.3) and restart the editor. Do not add `com.unity.test-framework` to a 2018.4 project: it ships a second `nunit.framework.dll` next to the one built into the editor and Unity then stops compiling scripts (see Troubleshooting).
3. Install [`uv`](https://docs.astral.sh/uv/) (Python 3.10+ is handled by uv) and open **Window → MCP for Unity** to configure your MCP client, exactly as on newer Unity versions. The stdio transport was verified on 2019.4; the HTTP transport shares the same Unity-side code but was not exercised.

Headless / CI start-up works as on other versions: `Unity -batchmode -projectPath <proj> -executeMethod MCPForUnity.Editor.McpCiBoot.StartStdioForCi` starts the stdio bridge.

## What does not work on 2019.4 (and 2018.4)

The engine/editor APIs below do not exist in 2019.4, so the corresponding tool actions return a clear error (`... requires Unity 20xx.x or newer`) instead of failing to compile:

| Area | Missing API | Behaviour on 2019.4 |
|---|---|---|
| `manage_ui` | Runtime UI Toolkit (`UIDocument`, `PanelSettings`) | Tool is registered but returns an error |
| `manage_graphics` `bake_get_settings` / `bake_set_settings` | `LightingSettings` (2020.1) | Returns an error |
| `manage_graphics` `stats_get` / `stats_list_counters`, `manage_profiler` `get_counters` | `ProfilerRecorder` / `ProfilerCategory` (2020.2) | Returns an error |
| `manage_build` | `StandaloneBuildSubtarget` (2021.2); `BuildOptions.CleanBuildCache`, `DetailedBuildReport` | Subtarget is always `Player`; those two build options are ignored |
| `manage_prefabs` (prefab stage), `get_prefab_stage` | `PrefabStage.mode`, `PrefabStageUtility.OpenPrefab` | Opening a stage falls back to `AssetDatabase.OpenAsset` (compiled, not exercised in the test run); stage `mode` reports `Unknown` |
| `manage_material` / prefab property blocks | `MaterialPropertyBlock.HasColor` (2021.1) | A color that is exactly transparent black is treated as "not set" |
| `execute_code` | `System.CodeDom` under *.NET Standard 2.0* API level | Use *.NET 4.x*, or install Roslyn from the MCP window |

Other 2019.4 differences handled by shims (no user-visible change): `NamedBuildTarget` → `BuildTargetGroup`, `UnityWebRequest.result`, `PackageInfo.GetAllRegisteredPackages` / `Client.Resolve` / `Client.AddAndRemove`, the pre-2021.2 `UnityEditor.Experimental.SceneManagement` prefab-stage namespace, `DropdownField` / `HelpBox` UI Toolkit controls (2021.1; a small compatible implementation is compiled in below that version), and `ClickEvent`.

Known limits worth knowing about:

* The editor window is built with UI Toolkit, which in 2019.4 is the early (pre-1.0) implementation. The main window, the EditorPrefs window and the setup window open and load their UXML/USS without any log errors, but the rendering was not inspected visually, so spacing/styling may differ from newer versions (USS properties added after 2019.4 are ignored by that parser).
* `execute_code` was verified with its CodeDom compiler (`compiler="codedom"`); the Roslyn path (installed via the MCP window) was not exercised on 2019.4.
* The old Mono `mcs` cannot read metadata from some newer assemblies (for example the netstandard build of Newtonsoft.Json). `execute_code` retries without those references, so snippets that use Newtonsoft types will not compile on 2019.4.
* Verified on 2019.4.30f1, built-in render pipeline, Windows editor: the package compiles under both API Compatibility Levels, the stdio bridge starts (including headless `-batchmode`), the repo's bridge smoke test (`Server/tests/e2e/bridge_smoke.py`) passes 7/7, and a sweep over scene, GameObject, component, material, asset, script, package, build, camera, test-runner, console and `execute_code` tools returned sensible results. URP/HDRP tools, the HTTP transport, play mode and the Unity test suite were not exercised.

## Additional limits on 2018.4

2018.4 only has the experimental UI Toolkit and an older editor/engine API surface, so on top of everything above:

| Area | Behaviour on 2018.4 |
|---|---|
| **MCP for Unity window** (Window → MCP for Unity) | A compact IMGUI window replaces the UI Toolkit one: transport (stdio/HTTP) and HTTP URL, start/stop/verify the bridge, and per-client Configure / Unregister. The EditorPrefs window, Blender/AssetGen/Tools/Resources panels and the in-window Roslyn installer are not available. The package's `.uxml` files are not understood by 2018.4's importer and log a handful of "USS in 'style' attribute is invalid" import warnings once; they are harmless. |
| `run_tests`, `get_test_job`, resources `get_tests*` | Return an error. 2018.4's built-in test runner has no `TestTools.TestRunner.Api`, and the Test Framework package cannot coexist with it. |
| `manage_profiler` `get_frame_timing` | Returns an error (`FrameTimingManager.CaptureFrameTimings` crashed the headless 2018.4 editor). |
| `manage_packages` `embed_package` | Returns an error (`Client.Embed` is 2019.x+). Other package actions work; listing uses a blocking `Client.List`. |
| Asset generation: importing downloaded `.zip` models | Not available (`System.IO.Compression` is not referenced by 2018.4 editor assemblies). |
| `refresh_unity` / script edits | Compilation is requested with `AssetDatabase.Refresh` (compiles only when scripts changed), and compile start/finish are derived from `EditorApplication.isCompiling`. |
| `manage_scene`/other tools reading `Tool.Custom`, `Physics.defaultMaxAngularSpeed`, `Profiler.enableAllocationCallstacks`, `GlobalObjectId`, `ModelImporter.materialImportMode` | Fall back to the closest 2018.4 equivalent or report the value as unavailable. |

Verified on 2018.4.32f1 (Windows, .NET 4.x Equivalent, built-in pipeline): the package compiles with 0 errors, the stdio bridge starts (headless and with the GUI editor), `Server/tests/e2e/bridge_smoke.py` passes 7/7, and a sweep over scene, GameObject, component, material, asset, script, graphics, package, build, camera, console, play-mode and `execute_code` (CodeDom) tools returned sensible results. The compact window was opened and rendered; HTTP transport, URP/HDRP and the Unity test suite were not exercised.

## Developing against 2018.4 / 2019.4

`MCPForUnity` must stay C# 7.3-clean (2018.4 and 2019.4 both compile at 7.3): no `new()`, switch expressions, `using var`, `??=`, `is not`, ranges/indices, nullable reference annotations, `static` local functions, or BCL APIs newer than .NET Framework 4.7.1 (`Math.Clamp`, `ProcessStartInfo.ArgumentList`, `string.Contains(char)`, `Path.GetRelativePath`, ...). Compile-check with a 2019.4 install:

```bash
# Real Unity compile (no tests): add the package to a throwaway 2018.4 / 2019.4 project, then
Unity.exe -batchmode -quit -projectPath <proj> -logFile compile.log   # and grep the log for "error CS"
```

`tools/compile-check.sh` (Roslyn at C# 9) keeps guarding the 2021.3+ side. APIs that appeared in 2019.x are gated with `UNITY_2019_4_OR_NEWER`, anything in the UI Toolkit windows with `UNITY_2019_1_OR_NEWER`, and the Test Framework code with `MCP_HAS_TEST_FRAMEWORK` (an asmdef `versionDefines` entry, so it is only defined when `com.unity.test-framework` is installed; `tools/compile-defines.txt` defines it for CI).

## Troubleshooting: Unity stops recompiling scripts after adding the package

**Symptom:** with the package in `Packages/manifest.json`, Unity 2019.4 (GUI and `-batchmode`) no longer rebuilds `Assembly-CSharp` and friends. `Library/ScriptAssemblies/*.dll` keeps its old timestamp, the log shows `Recompiling all scripts` followed by no `- Starting compile ...` lines (`CompileScripts: 0ms`), and the Console is empty. The MCP assemblies never appear and `Window → MCP for Unity` is missing.

**Cause:** the package depends on `com.unity.nuget.newtonsoft-json`, which ships `Newtonsoft.Json.dll`. If the project already has its own copy (typically `Assets/Plugins/Newtonsoft.Json.dll`), Unity 2019.4 sees two precompiled assemblies with the same name and silently skips script compilation altogether, with no error. Reproduced on 2019.4.30f1 in an empty project: adding any `Assets/Plugins/Newtonsoft.Json.dll` next to the package stops compilation; removing it restores it. It is not related to project size.

**Fix:** keep only one copy. Delete the project's `Assets/Plugins/Newtonsoft.Json.dll` (and its `.meta`) and let the package provide it. Check the version first: the package's is Json.NET 13.0.x (assembly version 13.0.0.0), so a project copy of 13.0.x is interchangeable, and other assemblies in the project keep resolving it by name. Then restart the editor (or use *Assets → Reimport* on the package) so Unity rebuilds.

Confirmed on a real large project (about 1600 scripts, .NET Standard 2.0 API level, stdio transport): after removing the duplicate DLL the first editor start did a full 6 s compile with 0 errors and rebuilt `Assembly-CSharp.dll` plus both MCPForUnity assemblies, the bridge connected, and incremental recompiles via `refresh_unity` worked. An MCP client session that was already running when the package was added keeps a closed stdio connection until it is restarted.

The same applies to any other plugin the package pulls in under a name your project already provides as a precompiled DLL; `package.json` only declares `com.unity.nuget.newtonsoft-json` (plus built-in modules).

On 2018.4 the same silent failure happens (a `PrecompiledAssemblyException: Multiple precompiled assemblies with the same name nunit.framework.dll` in the Console/log) when `com.unity.test-framework` / `com.unity.ext.nunit` is added to the project. Remove them from `Packages/manifest.json`.
