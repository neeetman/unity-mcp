using System;
using MCPForUnity.Editor.Helpers;
using Newtonsoft.Json.Linq;
using UnityEditor;

namespace MCPForUnity.Editor.Resources.Editor
{
    /// <summary>
    /// Provides information about the currently active editor tool.
    /// </summary>
    [McpForUnityResource("get_active_tool")]
    public static class ActiveTool
    {
        public static object HandleCommand(JObject @params)
        {
            try
            {
                Tool currentTool = UnityEditor.Tools.current;
                string toolName = currentTool.ToString();
                #if UNITY_2019_4_OR_NEWER
                bool customToolActive = UnityEditor.Tools.current == Tool.Custom;
#else
                bool customToolActive = false; // Tool.Custom does not exist before 2019.x
#endif
                string activeToolName = customToolActive ? EditorTools.GetActiveToolName() : toolName;

                var toolInfo = new
                {
                    activeTool = activeToolName,
                    isCustom = customToolActive,
                    pivotMode = UnityEditor.Tools.pivotMode.ToString(),
                    pivotRotation = UnityEditor.Tools.pivotRotation.ToString(),
                    handleRotation = new
                    {
                        x = UnityEditor.Tools.handleRotation.eulerAngles.x,
                        y = UnityEditor.Tools.handleRotation.eulerAngles.y,
                        z = UnityEditor.Tools.handleRotation.eulerAngles.z
                    },
                    handlePosition = new
                    {
                        x = UnityEditor.Tools.handlePosition.x,
                        y = UnityEditor.Tools.handlePosition.y,
                        z = UnityEditor.Tools.handlePosition.z
                    }
                };

                return new SuccessResponse("Retrieved active tool information.", toolInfo);
            }
            catch (Exception e)
            {
                return new ErrorResponse($"Error getting active tool: {e.Message}");
            }
        }
    }

    // Helper class for custom tool names
    internal static class EditorTools
    {
        public static string GetActiveToolName()
        {
#if UNITY_2019_4_OR_NEWER
            if (UnityEditor.Tools.current == Tool.Custom)
            {
                return "Unknown Custom Tool";
            }
#endif
            return UnityEditor.Tools.current.ToString();
        }
    }
}
