#if !MCP_HAS_TEST_FRAMEWORK
using System.Threading.Tasks;
using MCPForUnity.Editor.Helpers;
using Newtonsoft.Json.Linq;

// Stand-ins used when the Unity Test Framework package (com.unity.test-framework) is not part of
// the project. MCP_HAS_TEST_FRAMEWORK is defined by MCPForUnity.Editor.asmdef's versionDefines
// (Unity 2019.1+). It is never defined on Unity 2018.4, whose built-in test runner has no
// UnityEditor.TestTools.TestRunner.Api and clashes with the package's nunit.framework.dll, which is
// why the package does not depend on com.unity.test-framework.
namespace MCPForUnity.Editor.Services
{
    internal static class TestRunStatus
    {
        public static bool IsRunning => false;
        public static string Mode => null;
        public static long? StartedUnixMs => null;
        public static long? FinishedUnixMs => null;
    }

    internal static class TestJobManager
    {
        public static string CurrentJobId => null;
    }

    internal static class TestRunnerUnavailable
    {
        public const string Message =
            "The Unity Test Framework package (com.unity.test-framework) is not installed. " +
            "Install it from Package Manager to use the test tools (it requires Unity 2019.2 or newer).";
    }
}

namespace MCPForUnity.Editor.Tools
{
    [McpForUnityTool("run_tests", AutoRegister = false, Group = "testing")]
    public static class RunTests
    {
        public static Task<object> HandleCommand(JObject @params)
        {
            return Task.FromResult<object>(new ErrorResponse(Services.TestRunnerUnavailable.Message));
        }
    }

    [McpForUnityTool("get_test_job", AutoRegister = false, Group = "testing")]
    public static class GetTestJob
    {
        public static object HandleCommand(JObject @params)
        {
            return new ErrorResponse(Services.TestRunnerUnavailable.Message);
        }
    }
}

namespace MCPForUnity.Editor.Resources.Tests
{
    [McpForUnityResource("get_tests")]
    public static class GetTests
    {
        public static Task<object> HandleCommand(JObject @params)
        {
            return Task.FromResult<object>(new ErrorResponse(Services.TestRunnerUnavailable.Message));
        }
    }

    [McpForUnityResource("get_tests_for_mode")]
    public static class GetTestsForMode
    {
        public static Task<object> HandleCommand(JObject @params)
        {
            return Task.FromResult<object>(new ErrorResponse(Services.TestRunnerUnavailable.Message));
        }
    }
}
#endif
