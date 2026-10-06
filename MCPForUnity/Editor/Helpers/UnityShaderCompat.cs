using UnityEditor;
using UnityEngine;
#if UNITY_2019_1_OR_NEWER
using UnityEngine.Rendering;
#endif

namespace MCPForUnity.Editor.Helpers
{
    /// <summary>
    /// Part of MCP for Unity's compat-shim family (see UnityCompatShims.cs in Runtime/Helpers).
    /// Shader.GetPropertyCount / GetPropertyName / GetPropertyType / FindPropertyIndex were added in
    /// Unity 2019.1; 2018.4 only has the editor-only ShaderUtil equivalents.
    /// </summary>
    internal enum ShaderPropertyKind
    {
        Other,
        Color,
        Vector,
        Float,
        Range,
        Int,
        Texture,
    }

    internal static class UnityShaderCompat
    {
        public static int GetPropertyCount(Shader shader)
        {
#if UNITY_2019_1_OR_NEWER
            return shader.GetPropertyCount();
#else
            return ShaderUtil.GetPropertyCount(shader);
#endif
        }

        public static string GetPropertyName(Shader shader, int index)
        {
#if UNITY_2019_1_OR_NEWER
            return shader.GetPropertyName(index);
#else
            return ShaderUtil.GetPropertyName(shader, index);
#endif
        }

        public static ShaderPropertyKind GetPropertyKind(Shader shader, int index)
        {
#if UNITY_2019_1_OR_NEWER
            switch (shader.GetPropertyType(index))
            {
                case ShaderPropertyType.Color: return ShaderPropertyKind.Color;
                case ShaderPropertyType.Vector: return ShaderPropertyKind.Vector;
                case ShaderPropertyType.Float: return ShaderPropertyKind.Float;
                case ShaderPropertyType.Range: return ShaderPropertyKind.Range;
#if UNITY_2021_1_OR_NEWER
                case ShaderPropertyType.Int: return ShaderPropertyKind.Int;
#endif
                case ShaderPropertyType.Texture: return ShaderPropertyKind.Texture;
                default: return ShaderPropertyKind.Other;
            }
#else
            switch (ShaderUtil.GetPropertyType(shader, index))
            {
                case ShaderUtil.ShaderPropertyType.Color: return ShaderPropertyKind.Color;
                case ShaderUtil.ShaderPropertyType.Vector: return ShaderPropertyKind.Vector;
                case ShaderUtil.ShaderPropertyType.Float: return ShaderPropertyKind.Float;
                case ShaderUtil.ShaderPropertyType.Range: return ShaderPropertyKind.Range;
                case ShaderUtil.ShaderPropertyType.TexEnv: return ShaderPropertyKind.Texture;
                default: return ShaderPropertyKind.Other;
            }
#endif
        }

        public static int FindPropertyIndex(Shader shader, string name)
        {
#if UNITY_2019_1_OR_NEWER
            return shader.FindPropertyIndex(name);
#else
            int count = ShaderUtil.GetPropertyCount(shader);
            for (int i = 0; i < count; i++)
            {
                if (ShaderUtil.GetPropertyName(shader, i) == name)
                    return i;
            }
            return -1;
#endif
        }
    }
}
