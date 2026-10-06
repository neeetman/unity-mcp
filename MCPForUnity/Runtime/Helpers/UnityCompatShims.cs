namespace MCPForUnity.Runtime.Helpers
{
    /// <summary>
    /// Index of the version-compatibility shims MCP for Unity ships. These wrap Unity APIs
    /// that have been renamed, deprecated, or scheduled for removal across the Unity versions
    /// the package targets (2021 LTS → 6.x → CoreCLR 6.8). Routing through a shim keeps
    /// CS0618 warnings out of the build and survives the eventual property/method removal
    /// without recompiling call sites.
    ///
    /// Active shims (deprecated_since → removed_in):
    ///   • <see cref="UnityFindObjectsCompat"/> — Object.FindObjectsOfType → FindObjectsByType (2023.1)
    ///   • <see cref="UnityObjectIdCompat"/>    — InstanceID ↔ EntityId (6000.3 → 6000.6 CS0619)
    ///   • <see cref="UnityPhysicsCompat"/>     — Physics{,2D}.autoSyncTransforms (6000.0),
    ///                                            Physics{,2D}.autoSimulation → simulationMode (2022.2)
    ///   • <see cref="UnityAssembliesCompat"/>  — AppDomain.GetAssemblies →
    ///                                            UnityEngine.Assemblies.CurrentAssemblies (Unity 6.8 CoreCLR)
    ///
    /// Editor-side shims (Editor/Helpers, they need UnityEditor) that let the package compile on 2018.4 / 2019.4:
    ///   • UnityPlayerSettingsCompat      — NamedBuildTarget PlayerSettings overloads (2021.2) vs BuildTargetGroup
    ///   • UnityPrefabStageCompat         — PrefabStage.assetPath / mode / OpenPrefab (2020.1; Experimental namespace until 2021.2)
    ///   • UnityPackageManagerCompat      — PackageInfo.GetAllRegisteredPackages, Client.Resolve (2021.1); PackageInfo.FindForAssembly / FindForAssetPath (2019.x)
    ///   • UnityWebRequestCompat          — UnityWebRequest.result (2020.2) vs isNetworkError / isHttpError
    ///   • UIElementsCompat               — DropdownField / HelpBox for editors older than 2021.1
    ///   • UnityTypeCacheCompat           — TypeCache (2019.2) via an assembly scan
    ///   • UnityShaderCompat              — Shader.GetPropertyCount/Name/Type, FindPropertyIndex (2019.1) via ShaderUtil
    ///   • UnityCompilationCompat         — CompilationPipeline.compilationStarted/Finished, RequestScriptCompilation (2019.3)
    ///   • UnityRenderPipelineCompat      — GraphicsSettings.currentRenderPipeline (2019.3)
    /// Gates for APIs added in 2019.x use UNITY_2019_4_OR_NEWER (the oldest 2019 release verified), not the exact release.
    /// See docs/unity-2018.4-2019.4.md for the full list of what 2018.4 / 2019.4 cannot do.
    ///
    /// When to add a new shim:
    ///   1. The API is marked [Obsolete] AND the call site can't simply be deleted, OR
    ///   2. Three or more call sites need version gating for the same API, OR
    ///   3. A future Unity version has announced rename or removal.
    ///
    /// What does NOT belong in a shim: hot-path engine APIs (Transform.position, Vector3.*,
    /// GetComponent&lt;T&gt;), APIs Unity has not threatened to break (Mathf, Quaternion,
    /// most of AssetDatabase), and editor-internal undocumented APIs (those should break
    /// loudly so the package maintainers notice).
    ///
    /// Pattern: prefer #if UNITY_*_OR_NEWER for static dispatch when the new API exists in
    /// the SDK we compile against; use runtime reflection with a cached MethodInfo /
    /// PropertyInfo when the new API is in a version we don't yet target, or when the old
    /// API may eventually be removed (CS0619). Fail-soft: callers should treat missing APIs
    /// as no-ops, not throw.
    /// </summary>
    /// <remarks>
    /// This class is intentionally empty — its purpose is to anchor the catalog so any
    /// reader can <c>F12</c> from a shim file and land on the full list and policy.
    /// </remarks>
    public static class UnityCompatShims
    {
    }
}
