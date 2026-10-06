# Using MCP for Unity on Unity 2019.4

The package compiles and runs on **Unity 2019.4 LTS** (verified on 2019.4.30f1, Mono, built-in render pipeline) as well as 2021.3 → 6.x. Nothing about newer versions changed: version-specific code sits behind `#if UNITY_*_OR_NEWER` or in the `Unity*Compat.cs` shims, and the C# 8/9 syntax the package used to rely on was rewritten to plain C# 7.3 (which every Unity version accepts).

## Install into a 2019.4 project

1. Open **Window → Package Manager → + → Add package from git URL** and use
   `https://github.com/CoplayDev/unity-mcp.git?path=/MCPForUnity#main`
   (or, for a local checkout, add `"com.coplaydev.unity-mcp": "file:<absolute path>/MCPForUnity"` to `Packages/manifest.json`).
   Package Manager pulls in the two dependencies it needs, `com.unity.nuget.newtonsoft-json` 3.0.2 and `com.unity.test-framework`.
2. Recommended: **Edit → Project Settings → Player → Other Settings → Api Compatibility Level = .NET 4.x** (the default for most 2019.4 projects). With *.NET Standard 2.0* the package still compiles, but `execute_code` loses its CodeDom compiler (see below).
3. Install [`uv`](https://docs.astral.sh/uv/) (Python 3.10+ is handled by uv) and open **Window → MCP for Unity** to configure your MCP client, exactly as on newer Unity versions. The stdio transport was verified on 2019.4; the HTTP transport shares the same Unity-side code but was not exercised.

Headless / CI start-up works as on other versions: `Unity -batchmode -projectPath <proj> -executeMethod MCPForUnity.Editor.McpCiBoot.StartStdioForCi` starts the stdio bridge.

## What does not work on 2019.4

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

## Developing against 2019.4

`MCPForUnity` must stay C# 7.3-clean: no `new()`, switch expressions, `using var`, `??=`, `is not`, ranges/indices, nullable reference annotations, `static` local functions, or BCL APIs newer than .NET Framework 4.7.1 (`Math.Clamp`, `ProcessStartInfo.ArgumentList`, `string.Contains(char)`, `Path.GetRelativePath`, ...). Compile-check with a 2019.4 install:

```bash
# Real Unity compile (no tests): add the package to a throwaway 2019.4 project, then
Unity.exe -batchmode -quit -projectPath <proj> -logFile compile.log   # and grep the log for "error CS"
```

`tools/compile-check.sh` (Roslyn at C# 9) keeps guarding the 2021.3+ side.

## Troubleshooting: Unity stops recompiling scripts after adding the package

**Symptom:** with the package in `Packages/manifest.json`, Unity 2019.4 (GUI and `-batchmode`) no longer rebuilds `Assembly-CSharp` and friends. `Library/ScriptAssemblies/*.dll` keeps its old timestamp, the log shows `Recompiling all scripts` followed by no `- Starting compile ...` lines (`CompileScripts: 0ms`), and the Console is empty. The MCP assemblies never appear and `Window → MCP for Unity` is missing.

**Cause:** the package depends on `com.unity.nuget.newtonsoft-json`, which ships `Newtonsoft.Json.dll`. If the project already has its own copy (typically `Assets/Plugins/Newtonsoft.Json.dll`), Unity 2019.4 sees two precompiled assemblies with the same name and silently skips script compilation altogether, with no error. Reproduced on 2019.4.30f1 in an empty project: adding any `Assets/Plugins/Newtonsoft.Json.dll` next to the package stops compilation; removing it restores it. It is not related to project size.

**Fix:** keep only one copy. Delete the project's `Assets/Plugins/Newtonsoft.Json.dll` (and its `.meta`) and let the package provide it. Check the version first: the package's is Json.NET 13.0.x (assembly version 13.0.0.0), so a project copy of 13.0.x is interchangeable, and other assemblies in the project keep resolving it by name. Then restart the editor (or use *Assets → Reimport* on the package) so Unity rebuilds.

Confirmed on a real large project (about 1600 scripts, .NET Standard 2.0 API level, stdio transport): after removing the duplicate DLL the first editor start did a full 6 s compile with 0 errors and rebuilt `Assembly-CSharp.dll` plus both MCPForUnity assemblies, the bridge connected, and incremental recompiles via `refresh_unity` worked. An MCP client session that was already running when the package was added keeps a closed stdio connection until it is restarted.

The same applies to any other plugin the package pulls in under a name your project already provides as a precompiled DLL; `package.json` only declares `com.unity.nuget.newtonsoft-json` and `com.unity.test-framework`.
