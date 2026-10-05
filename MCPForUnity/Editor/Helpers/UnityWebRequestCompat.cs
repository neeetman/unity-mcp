using UnityEngine.Networking;

namespace MCPForUnity.Editor.Helpers
{
    // Part of MCP for Unity's compat-shim family. See UnityCompatShims.cs (Runtime/Helpers)
    // for the full list of shims and the policy for adding one.
    /// <summary>
    /// <c>UnityWebRequest.result</c> was added in 2020.2; earlier editors expose isNetworkError / isHttpError.
    /// </summary>
    public static class UnityWebRequestCompat
    {
        public static bool IsSuccess(UnityWebRequest request)
        {
#if UNITY_2020_2_OR_NEWER
            return request.result == UnityWebRequest.Result.Success;
#else
            return !request.isNetworkError && !request.isHttpError;
#endif
        }
    }
}
