using System;
using System.Collections.Generic;
using UnityEditor;
using MCPForUnity.Editor.Helpers;

namespace MCPForUnity.Editor.Tools.Build
{
    public static class BuildSettingsHelper
    {
        public static object ReadProperty(string property, NamedBuildTargetCompat namedTarget)
        {
            switch (property.ToLowerInvariant())
            {
                case "product_name":
                    return new { property, value = PlayerSettings.productName };
                case "company_name":
                    return new { property, value = PlayerSettings.companyName };
                case "version":
                    return new { property, value = PlayerSettings.bundleVersion };
                case "bundle_id":
                    return new { property, value = UnityPlayerSettingsCompat.GetApplicationIdentifier(namedTarget) };
                case "scripting_backend":
                    var backend = UnityPlayerSettingsCompat.GetScriptingBackend(namedTarget);
                    return new { property, value = backend == ScriptingImplementation.IL2CPP ? "il2cpp" : "mono" };
                case "defines":
                    return new { property, value = UnityPlayerSettingsCompat.GetScriptingDefineSymbols(namedTarget) };
                case "architecture":
                    var arch = UnityPlayerSettingsCompat.GetArchitecture(namedTarget);
                    string archName = arch == 0 ? "x86_64" : arch == 1 ? "arm64" : arch == 2 ? "universal" : "unknown";
                    return new { property, value = archName, raw = arch };
                default:
                    return null;
            }
        }

        public static string WriteProperty(string property, string value, NamedBuildTargetCompat namedTarget)
        {
            try
            {
                switch (property.ToLowerInvariant())
                {
                    case "product_name":
                        PlayerSettings.productName = value;
                        return null;
                    case "company_name":
                        PlayerSettings.companyName = value;
                        return null;
                    case "version":
                        PlayerSettings.bundleVersion = value;
                        return null;
                    case "bundle_id":
                        UnityPlayerSettingsCompat.SetApplicationIdentifier(namedTarget, value);
                        return null;
                    case "scripting_backend":
                        var backendValue = value.ToLowerInvariant();
                        if (backendValue != "il2cpp" && backendValue != "mono")
                            return $"Unknown scripting_backend '{value}'. Valid: mono, il2cpp";
                        var impl = backendValue == "il2cpp"
                            ? ScriptingImplementation.IL2CPP
                            : ScriptingImplementation.Mono2x;
                        UnityPlayerSettingsCompat.SetScriptingBackend(namedTarget, impl);
                        return null;
                    case "defines":
                        UnityPlayerSettingsCompat.SetScriptingDefineSymbols(namedTarget, value);
                        return null;
                    case "architecture":
                        string archKey = value.ToLowerInvariant();
                        int arch = archKey == "x86_64" || archKey == "none" || archKey == "default" ? 0
                            : archKey == "arm64" ? 1
                            : archKey == "universal" ? 2
                            : -1;
                        if (arch < 0)
                            return $"Unknown architecture '{value}'. Valid: x86_64, arm64, universal";
                        UnityPlayerSettingsCompat.SetArchitecture(namedTarget, arch);
                        return null;
                    default:
                        return $"Unknown property '{property}'. Valid: product_name, company_name, version, bundle_id, scripting_backend, defines, architecture";
                }
            }
            catch (Exception ex)
            {
                return $"Failed to set {property}: {ex.Message}";
            }
        }

        public static readonly IReadOnlyList<string> ValidProperties = new[]
        {
            "product_name", "company_name", "version", "bundle_id",
            "scripting_backend", "defines", "architecture"
        };
    }
}
