using UnityEditor;
#if UNITY_2021_2_OR_NEWER
using UnityEditor.Build;
#endif

namespace MCPForUnity.Editor.Helpers
{
    // Part of MCP for Unity's compat-shim family. See UnityCompatShims.cs (Runtime/Helpers)
    // for the full list of shims and the policy for adding one.
    /// <summary>
    /// Identifies a build target for <see cref="UnityPlayerSettingsCompat"/>. Wraps
    /// <c>UnityEditor.Build.NamedBuildTarget</c> on 2021.2+, where the BuildTargetGroup
    /// overloads of PlayerSettings were deprecated; on older versions only the group exists.
    /// </summary>
    public readonly struct NamedBuildTargetCompat
    {
        public BuildTargetGroup Group { get; }

        private NamedBuildTargetCompat(BuildTargetGroup group)
        {
            Group = group;
        }

        public static NamedBuildTargetCompat FromBuildTargetGroup(BuildTargetGroup group)
        {
            return new NamedBuildTargetCompat(group);
        }

#if UNITY_2021_2_OR_NEWER
        internal NamedBuildTarget Named => NamedBuildTarget.FromBuildTargetGroup(Group);
#endif
    }

    /// <summary>
    /// PlayerSettings accessors keyed by <see cref="NamedBuildTargetCompat"/>.
    /// Pre-2021.2 Unity has the same settings keyed by BuildTargetGroup.
    /// </summary>
    public static class UnityPlayerSettingsCompat
    {
        public static string GetApplicationIdentifier(NamedBuildTargetCompat target)
        {
#if UNITY_2021_2_OR_NEWER
            return PlayerSettings.GetApplicationIdentifier(target.Named);
#else
            return PlayerSettings.GetApplicationIdentifier(target.Group);
#endif
        }

        public static void SetApplicationIdentifier(NamedBuildTargetCompat target, string identifier)
        {
#if UNITY_2021_2_OR_NEWER
            PlayerSettings.SetApplicationIdentifier(target.Named, identifier);
#else
            PlayerSettings.SetApplicationIdentifier(target.Group, identifier);
#endif
        }

        public static ScriptingImplementation GetScriptingBackend(NamedBuildTargetCompat target)
        {
#if UNITY_2021_2_OR_NEWER
            return PlayerSettings.GetScriptingBackend(target.Named);
#else
            return PlayerSettings.GetScriptingBackend(target.Group);
#endif
        }

        public static void SetScriptingBackend(NamedBuildTargetCompat target, ScriptingImplementation implementation)
        {
#if UNITY_2021_2_OR_NEWER
            PlayerSettings.SetScriptingBackend(target.Named, implementation);
#else
            PlayerSettings.SetScriptingBackend(target.Group, implementation);
#endif
        }

        public static string GetScriptingDefineSymbols(NamedBuildTargetCompat target)
        {
#if UNITY_2021_2_OR_NEWER
            return PlayerSettings.GetScriptingDefineSymbols(target.Named);
#else
            return PlayerSettings.GetScriptingDefineSymbolsForGroup(target.Group);
#endif
        }

        public static void SetScriptingDefineSymbols(NamedBuildTargetCompat target, string defines)
        {
#if UNITY_2021_2_OR_NEWER
            PlayerSettings.SetScriptingDefineSymbols(target.Named, defines);
#else
            PlayerSettings.SetScriptingDefineSymbolsForGroup(target.Group, defines);
#endif
        }

        public static int GetArchitecture(NamedBuildTargetCompat target)
        {
#if UNITY_2021_2_OR_NEWER
            return PlayerSettings.GetArchitecture(target.Named);
#else
            return PlayerSettings.GetArchitecture(target.Group);
#endif
        }

        public static void SetArchitecture(NamedBuildTargetCompat target, int architecture)
        {
#if UNITY_2021_2_OR_NEWER
            PlayerSettings.SetArchitecture(target.Named, architecture);
#else
            PlayerSettings.SetArchitecture(target.Group, architecture);
#endif
        }
    }
}
