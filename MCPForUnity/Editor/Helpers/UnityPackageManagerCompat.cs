using System;
using System.Linq;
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
    /// editors get a blocking <c>Client.List</c> and an <c>AssetDatabase.Refresh</c> respectively).
    /// </summary>
    public static class UnityPackageManagerCompat
    {
        public static PackageInfo[] GetAllRegisteredPackages()
        {
#if UNITY_2021_1_OR_NEWER
            return PackageInfo.GetAllRegisteredPackages();
#else
            ListRequest request = Client.List(true, true);
            var deadline = DateTime.UtcNow.AddSeconds(15);
            while (!request.IsCompleted && DateTime.UtcNow < deadline)
                System.Threading.Thread.Sleep(10);

            if (!request.IsCompleted || request.Status != StatusCode.Success)
                return new PackageInfo[0];
            return request.Result.ToArray();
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
