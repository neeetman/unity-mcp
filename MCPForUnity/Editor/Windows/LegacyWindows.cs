#if !UNITY_2019_1_OR_NEWER
using System;
using System.Collections.Generic;
using MCPForUnity.Editor.Clients;
using MCPForUnity.Editor.Constants;
using MCPForUnity.Editor.Dependencies;
using MCPForUnity.Editor.Dependencies.Models;
using MCPForUnity.Editor.Helpers;
using MCPForUnity.Editor.Models;
using MCPForUnity.Editor.Services;
using UnityEditor;
using UnityEngine;

// Unity 2018.4 only ships the experimental UnityEngine.Experimental.UIElements, whose API and UXML/USS
// dialect differ from the UnityEngine.UIElements the real windows (the rest of this folder) are built on.
// These compact IMGUI windows keep the same static entry points so menu items and services work unchanged.
namespace MCPForUnity.Editor.Windows
{
    public class MCPForUnityEditorWindow : EditorWindow
    {
        private static readonly List<MCPForUnityEditorWindow> OpenWindows = new List<MCPForUnityEditorWindow>();

        private Vector2 _scroll;
        private string _bridgeMessage;
        private bool _busy;

        public static void ShowWindow()
        {
            var window = GetWindow<MCPForUnityEditorWindow>(ProductInfo.ProductName);
            window.minSize = new Vector2(420, 340);
            window.Show();
            window.Focus();
        }

        public static bool HasAnyOpenWindow()
        {
            return OpenWindows.Count > 0;
        }

        public static void CloseAllOpenWindows()
        {
            foreach (var window in OpenWindows.ToArray())
            {
                if (window != null)
                    window.Close();
            }
        }

        internal static void CloseAllWindows()
        {
            CloseAllOpenWindows();
        }

        internal static void RequestHealthVerification()
        {
            foreach (var window in OpenWindows)
            {
                if (window != null)
                    window.Repaint();
            }
        }

        private void OnEnable()
        {
            if (!OpenWindows.Contains(this))
                OpenWindows.Add(this);
            titleContent = new GUIContent(ProductInfo.ProductName);
        }

        private void OnDisable()
        {
            OpenWindows.Remove(this);
        }

        private void OnInspectorUpdate()
        {
            Repaint();
        }

        private void OnGUI()
        {
            _scroll = EditorGUILayout.BeginScrollView(_scroll);

            EditorGUILayout.LabelField(ProductInfo.ProductName, EditorStyles.boldLabel);
            EditorGUILayout.HelpBox(
                "Compact window for Unity 2018.4. The full window needs UI Toolkit (Unity 2019.1+); " +
                "all tools work the same.",
                MessageType.Info);

            DrawConnection();
            EditorGUILayout.Space();
            DrawClients();

            EditorGUILayout.EndScrollView();
        }

        private void DrawConnection()
        {
            EditorGUILayout.LabelField("Connection", EditorStyles.boldLabel);

            var cache = EditorConfigurationCache.Instance;
            var bridge = MCPServiceLocator.Bridge;

            bool useHttp = cache.UseHttpTransport;
            EditorGUI.BeginChangeCheck();
            bool newUseHttp = EditorGUILayout.Popup("Transport", useHttp ? 1 : 0, new[] { "Stdio", "HTTP" }) == 1;
            if (EditorGUI.EndChangeCheck() && newUseHttp != useHttp)
                cache.SetUseHttpTransport(newUseHttp);

            if (newUseHttp)
            {
                EditorGUI.BeginChangeCheck();
                string url = EditorGUILayout.TextField("HTTP URL", cache.HttpBaseUrl);
                if (EditorGUI.EndChangeCheck())
                    cache.SetHttpBaseUrl(url);
            }

            string state = bridge.IsRunning
                ? "Running" + (bridge.ActiveMode.HasValue ? " (" + bridge.ActiveMode.Value + ")" : string.Empty)
                    + (bridge.CurrentPort > 0 ? ", port " + bridge.CurrentPort : string.Empty)
                : "Stopped";
            EditorGUILayout.LabelField("Bridge", state);

            using (new EditorGUI.DisabledScope(_busy))
            {
                EditorGUILayout.BeginHorizontal();
                if (GUILayout.Button(bridge.IsRunning ? "Stop Bridge" : "Start Bridge"))
                    ToggleBridge(bridge);
                if (GUILayout.Button("Verify"))
                    Verify(bridge);
                EditorGUILayout.EndHorizontal();
            }

            if (!string.IsNullOrEmpty(_bridgeMessage))
                EditorGUILayout.HelpBox(_bridgeMessage, MessageType.None);
        }

        private async void ToggleBridge(IBridgeControlService bridge)
        {
            _busy = true;
            try
            {
                if (bridge.IsRunning)
                {
                    await bridge.StopAsync();
                    _bridgeMessage = "Bridge stopped.";
                }
                else
                {
                    bool started = await bridge.StartAsync();
                    _bridgeMessage = started ? "Bridge started." : "Bridge failed to start; see the Console.";
                }
            }
            catch (Exception ex)
            {
                _bridgeMessage = ex.Message;
            }
            finally
            {
                _busy = false;
                Repaint();
            }
        }

        private async void Verify(IBridgeControlService bridge)
        {
            _busy = true;
            try
            {
                var result = await bridge.VerifyAsync();
                _bridgeMessage = (result.Success ? "OK: " : "Failed: ") + result.Message;
            }
            catch (Exception ex)
            {
                _bridgeMessage = ex.Message;
            }
            finally
            {
                _busy = false;
                Repaint();
            }
        }

        private static void DrawClients()
        {
            EditorGUILayout.LabelField("MCP clients", EditorStyles.boldLabel);

            var service = MCPServiceLocator.Client;
            foreach (var client in service.GetAllClients())
            {
                EditorGUILayout.BeginHorizontal();
                EditorGUILayout.LabelField(client.DisplayName, GUILayout.MinWidth(120));
                EditorGUILayout.LabelField(client.Status.ToString(), GUILayout.Width(110));
                using (new EditorGUI.DisabledScope(!client.SupportsAutoConfigure))
                {
                    if (GUILayout.Button(client.GetConfigureActionLabel(), GUILayout.Width(120)))
                    {
                        try
                        {
                            service.ConfigureClient(client);
                        }
                        catch (Exception ex)
                        {
                            McpLog.Error("Failed to configure " + client.DisplayName + ": " + ex.Message);
                        }
                    }
                }
                EditorGUILayout.EndHorizontal();
            }

            if (GUILayout.Button("Refresh client status"))
            {
                foreach (var client in service.GetAllClients())
                    service.CheckClientStatus(client, false);
            }
        }
    }

    public class MCPSetupWindow : EditorWindow
    {
        private DependencyCheckResult _dependencyResult;

        public static void ShowWindow(DependencyCheckResult dependencyResult = null)
        {
            var window = GetWindow<MCPSetupWindow>("MCP Setup");
            window.minSize = new Vector2(420, 260);
            window._dependencyResult = dependencyResult ?? DependencyManager.CheckAllDependencies();
            window.Show();
        }

        private void OnGUI()
        {
            EditorGUILayout.LabelField("Dependencies", EditorStyles.boldLabel);
            if (_dependencyResult == null)
                _dependencyResult = DependencyManager.CheckAllDependencies();

            foreach (var dep in _dependencyResult.Dependencies)
            {
                string line = dep.IsAvailable
                    ? "OK" + (string.IsNullOrEmpty(dep.Version) ? string.Empty : " (" + dep.Version + ")")
                    : "Missing" + (dep.IsRequired ? " (required)" : " (optional)");
                EditorGUILayout.LabelField(dep.Name, line);
                if (!dep.IsAvailable && !string.IsNullOrEmpty(dep.InstallationHint))
                    EditorGUILayout.HelpBox(dep.InstallationHint, MessageType.None);
            }

            EditorGUILayout.Space();
            if (GUILayout.Button("Re-check"))
                _dependencyResult = DependencyManager.CheckAllDependencies();
            if (GUILayout.Button("Open MCP window"))
                MCPForUnityEditorWindow.ShowWindow();
        }
    }

    public static class EditorPrefsWindow
    {
        public static void ShowWindow()
        {
            EditorUtility.DisplayDialog(
                ProductInfo.ProductName,
                "The EditorPrefs editor needs UI Toolkit (Unity 2019.1+). Keys starting with \"MCPForUnity.\" live in the " +
                "registry under HKCU\\Software\\Unity Technologies\\UnityEditor 2018.x (Windows).",
                "OK");
        }
    }
}
#endif
