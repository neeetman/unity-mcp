using UnityEngine;
using UnityEngine.Rendering;

namespace MCPForUnity.Editor.Helpers
{
    /// <summary>
    /// Part of MCP for Unity's compat-shim family (see UnityCompatShims.cs in Runtime/Helpers).
    /// <c>GraphicsSettings.currentRenderPipeline</c> (which also honours a per-quality-level override)
    /// arrived after 2018.4, where only <c>GraphicsSettings.renderPipelineAsset</c> exists. Returned as a
    /// <see cref="ScriptableObject"/> because the asset base class moved out of the Experimental namespace in 2019.1.
    /// </summary>
    internal static class UnityRenderPipelineCompat
    {
        public static ScriptableObject CurrentAsset
        {
            get
            {
#if UNITY_2019_4_OR_NEWER
                return GraphicsSettings.currentRenderPipeline;
#else
                return GraphicsSettings.renderPipelineAsset;
#endif
            }
        }
    }
}
