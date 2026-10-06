using System;
using System.Linq;
using System.Reflection;
using UnityEditor;
using UnityEditor.PackageManager;
using UnityEditor.PackageManager.Requests;
using PackageInfo = UnityEditor.PackageManager.PackageInfo;

namespace MCPForUnity.Editor.Helpers
{
    // Part of MCP for Unity's compat-shim family. See UnityCompatShims.cs (Runtime/Helpers)
    // for the full list of shims and the policy for adding one.
    /// <summary>
    /// Package Manager calls that only exist in newer editors:
    /// <c>PackageInfo.GetAllRegisteredPackages</c> and <c>Client.Resolve</c> (2021.1+ here; the older
    /// editors get a blocking <c>Client.List</c> and an <c>AssetDatabase.Refresh</c> respectively), plus
    /// <c>PackageInfo.FindForAssembly</c> / <c>FindForAssetPath</c> (2019.4+ here; 2018.4 resolves them
    /// from the assembly definition path and the registered package list).
    /// </summary>
    public static class UnityPackageManagerCompat
    {
        public static PackageInfo[] GetAllRegisteredPackages()
        {
#if UNITY_2021_1_OR_NEWER
            return PackageInfo.GetAllRegisteredPackages();
#else
            if (_registeredPackages != null)
                return _registeredPackages;

#if UNITY_2019_4_OR_NEWER
            ListRequest request = Client.List(true, true);
#else
            ListRequest request = Client.List();
#endif
            var deadline = DateTime.UtcNow.AddSeconds(15);
            while (!request.IsCompleted && DateTime.UtcNow < deadline)
                System.Threading.Thread.Sleep(10);

            if (!request.IsCompleted || request.Status != StatusCode.Success)
                return new PackageInfo[0];
            _registeredPackages = request.Result.ToArray();
            return _registeredPackages;
#endif
        }

#if !UNITY_2021_1_OR_NEWER
        private static PackageInfo[] _registeredPackages;
#endif

        public static PackageInfo FindForAssembly(Assembly assembly)
        {
#if UNITY_2019_4_OR_NEWER
            return PackageInfo.FindForAssembly(assembly);
#else
            string asmdefPath = UnityEditor.Compilation.CompilationPipeline.GetAssemblyDefinitionFilePathFromAssemblyName(assembly.GetName().Name);
            return string.IsNullOrEmpty(asmdefPath) ? null : FindForAssetPath(asmdefPath);
#endif
        }

        public static PackageInfo FindForAssetPath(string assetPath)
        {
#if UNITY_2019_4_OR_NEWER
            return PackageInfo.FindForAssetPath(assetPath);
#else
            const string prefix = "Packages/";
            if (string.IsNullOrEmpty(assetPath) || !assetPath.StartsWith(prefix, StringComparison.Ordinal))
                return null;

            int end = assetPath.IndexOf('/', prefix.Length);
            string name = end < 0 ? assetPath.Substring(prefix.Length) : assetPath.Substring(prefix.Length, end - prefix.Length);
            return GetAllRegisteredPackages().FirstOrDefault(p => p.name == name);
#endif
        }

        public static void Resolve()
        {
#if UNITY_2021_1_OR_NEWER
            Client.Resolve();
#else
            AssetDatabase.Refresh();
#endif
        }
    }
}
