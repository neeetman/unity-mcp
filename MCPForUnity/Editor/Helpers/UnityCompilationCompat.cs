using System;
using UnityEditor;
using UnityEditor.Compilation;

namespace MCPForUnity.Editor.Helpers
{
    /// <summary>
    /// Part of MCP for Unity's compat-shim family (see UnityCompatShims.cs in Runtime/Helpers).
    /// <c>CompilationPipeline.compilationStarted</c> / <c>compilationFinished</c> and
    /// <c>RequestScriptCompilation</c> arrived after 2018.4. There the events are derived from
    /// <see cref="EditorApplication.isCompiling"/> and a compile request is an
    /// <see cref="AssetDatabase.Refresh()"/> (which only compiles when scripts changed).
    /// </summary>
    internal static class UnityCompilationCompat
    {
#if UNITY_2019_4_OR_NEWER
        public static event Action<object> compilationStarted
        {
            add { CompilationPipeline.compilationStarted += value; }
            remove { CompilationPipeline.compilationStarted -= value; }
        }

        public static event Action<object> compilationFinished
        {
            add { CompilationPipeline.compilationFinished += value; }
            remove { CompilationPipeline.compilationFinished -= value; }
        }

        public static void RequestScriptCompilation()
        {
            CompilationPipeline.RequestScriptCompilation();
        }
#else
        private static Action<object> _started;
        private static Action<object> _finished;
        private static bool _wasCompiling;
        private static bool _polling;

        public static event Action<object> compilationStarted
        {
            add { _started += value; StartPolling(); }
            remove { _started -= value; }
        }

        public static event Action<object> compilationFinished
        {
            add { _finished += value; StartPolling(); }
            remove { _finished -= value; }
        }

        public static void RequestScriptCompilation()
        {
            AssetDatabase.Refresh();
        }

        private static void StartPolling()
        {
            if (_polling)
                return;
            _polling = true;
            _wasCompiling = EditorApplication.isCompiling;
            EditorApplication.update += Poll;
        }

        private static void Poll()
        {
            bool compiling = EditorApplication.isCompiling;
            if (compiling == _wasCompiling)
                return;

            _wasCompiling = compiling;
            var handler = compiling ? _started : _finished;
            if (handler != null)
                handler(null);
        }
#endif
    }
}
