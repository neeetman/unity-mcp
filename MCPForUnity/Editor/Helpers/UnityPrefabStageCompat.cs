using UnityEditor;
using UnityEditor.SceneManagement;
#if !UNITY_2021_2_OR_NEWER
using UnityEditor.Experimental.SceneManagement;
#endif
using UnityEngine;

namespace MCPForUnity.Editor.Helpers
{
    // Part of MCP for Unity's compat-shim family. See UnityCompatShims.cs (Runtime/Helpers)
    // for the full list of shims and the policy for adding one.
    /// <summary>
    /// PrefabStage members that differ before Unity 2020.1 (<c>prefabAssetPath</c> vs <c>assetPath</c>,
    /// no <c>mode</c> / <c>PrefabStageUtility.OpenPrefab</c>). The PrefabStage types themselves moved out of
    /// <c>UnityEditor.Experimental.SceneManagement</c> in 2021.2.
    /// </summary>
    internal static class UnityPrefabStageCompat
    {
        public static string GetAssetPath(PrefabStage stage)
        {
#if UNITY_2020_1_OR_NEWER
            return stage.assetPath;
#else
            return stage.prefabAssetPath;
#endif
        }

        public static string GetModeName(PrefabStage stage)
        {
#if UNITY_2020_1_OR_NEWER
            return stage.mode.ToString();
#else
            return "Unknown";
#endif
        }

        public static PrefabStage OpenPrefab(string assetPath)
        {
#if UNITY_2021_3_OR_NEWER
            return PrefabStageUtility.OpenPrefab(assetPath);
#else
            var asset = AssetDatabase.LoadAssetAtPath<GameObject>(assetPath);
            if (asset == null || !AssetDatabase.OpenAsset(asset))
                return null;
            return PrefabStageUtility.GetCurrentPrefabStage();
#endif
        }
    }
}
