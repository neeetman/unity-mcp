using System.Linq;
using MCPForUnity.Editor.Clients;
using MCPForUnity.Editor.Helpers;
using MCPForUnity.Editor.Tools;
using NUnit.Framework;
using UnityEditor;
using UnityEngine;

namespace MCPForUnityTests.Editor.Helpers
{
    /// <summary>
    /// The shims that stand in for APIs missing from older editors (2018.4) must agree with the
    /// real API on the editors that have it, so these run the same assertions on every version.
    /// </summary>
    public class UnityCompatShimTests
    {
        [Test]
        public void TypeCacheCompat_FindsToolsByAttribute()
        {
            var types = UnityTypeCacheCompat.GetTypesWithAttribute<McpForUnityToolAttribute>();
            Assert.Greater(types.Count, 0);
            Assert.IsTrue(types.Contains(typeof(ManageScene)));
        }

        [Test]
        public void TypeCacheCompat_DerivedTypesExcludeBaseAndIncludeImplementers()
        {
            var types = UnityTypeCacheCompat.GetTypesDerivedFrom<IMcpClientConfigurator>();
            Assert.IsFalse(types.Contains(typeof(IMcpClientConfigurator)));
            Assert.IsTrue(types.Any(t => t.IsClass && !t.IsAbstract));
        }

        [Test]
        public void TypeCacheCompat_FindsMethodsByAttribute()
        {
            var methods = UnityTypeCacheCompat.GetMethodsWithAttribute<MenuItem>();
            Assert.IsTrue(methods.Any(m => m.DeclaringType != null && m.DeclaringType.Namespace == "MCPForUnity.Editor.MenuItems"));
        }

        [Test]
        public void ShaderCompat_ListsStandardShaderProperties()
        {
            var shader = Shader.Find("Standard");
            if (shader == null)
                Assert.Ignore("Standard shader not available (non built-in pipeline).");

            int count = UnityShaderCompat.GetPropertyCount(shader);
            Assert.Greater(count, 0);

            int colorIndex = UnityShaderCompat.FindPropertyIndex(shader, "_Color");
            Assert.GreaterOrEqual(colorIndex, 0);
            Assert.AreEqual("_Color", UnityShaderCompat.GetPropertyName(shader, colorIndex));
            Assert.AreEqual(ShaderPropertyKind.Color, UnityShaderCompat.GetPropertyKind(shader, colorIndex));
            Assert.AreEqual(-1, UnityShaderCompat.FindPropertyIndex(shader, "_DoesNotExist"));
        }

        [Test]
        public void PackageManagerCompat_ResolvesThePackageThatOwnsAnAssembly()
        {
            var info = UnityPackageManagerCompat.FindForAssembly(typeof(UnityTypeCacheCompat).Assembly);
            Assert.IsNotNull(info);
            Assert.AreEqual("com.coplaydev.unity-mcp", info.name);
        }

        [Test]
        public void PackageManagerCompat_FindForAssetPath_RejectsNonPackagePaths()
        {
            Assert.IsNull(UnityPackageManagerCompat.FindForAssetPath("Assets/Anything.cs"));
            Assert.IsNull(UnityPackageManagerCompat.FindForAssetPath(null));
        }

        [Test]
        public void RenderPipelineCompat_MatchesActivePipelineKind()
        {
            bool builtIn = UnityRenderPipelineCompat.CurrentAsset == null;
            Assert.AreEqual(builtIn, RenderPipelineUtility.GetActivePipeline() == RenderPipelineUtility.PipelineKind.BuiltIn);
        }
    }
}
