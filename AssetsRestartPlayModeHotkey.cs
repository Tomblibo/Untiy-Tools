#if UNITY_EDITOR
using UnityEditor;
using UnityEngine;
using System.Reflection;

public class RestartPlayModeHotkey : MonoBehaviour
{
    private static bool pendingRestart;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
    private static void CreateHotkeyListener()
    {
        var go = new GameObject("[Editor Restart PlayMode Hotkey]");
        go.hideFlags = HideFlags.HideAndDontSave;
        DontDestroyOnLoad(go);
        go.AddComponent<RestartPlayModeHotkey>();
    }

    private void Update()
    {
        bool ctrl = Input.GetKey(KeyCode.LeftControl) || Input.GetKey(KeyCode.RightControl);

        // Ctrl + F1
        if (ctrl && Input.GetKeyDown(KeyCode.F1))
        {
            Restart();
        }

        // 备用：Ctrl + Shift + R
        bool shift = Input.GetKey(KeyCode.LeftShift) || Input.GetKey(KeyCode.RightShift);
        if (ctrl && shift && Input.GetKeyDown(KeyCode.R))
        {
            Restart();
        }
    }

    [MenuItem("Tools/Restart Play Mode")]
    private static void Restart()
    {
        if (pendingRestart)
            return;

        ClearConsole();

        if (!EditorApplication.isPlaying)
        {
            EditorApplication.isPlaying = true;
            return;
        }

        pendingRestart = true;
        EditorApplication.playModeStateChanged += OnPlayModeStateChanged;
        EditorApplication.isPlaying = false;
    }

    private static void OnPlayModeStateChanged(PlayModeStateChange state)
    {
        if (state == PlayModeStateChange.EnteredEditMode && pendingRestart)
        {
            EditorApplication.playModeStateChanged -= OnPlayModeStateChanged;
            pendingRestart = false;

            EditorApplication.delayCall += () =>
            {
                EditorApplication.isPlaying = true;
            };
        }
    }

    private static void ClearConsole()
    {
        var logEntries = System.Type.GetType("UnityEditor.LogEntries,UnityEditor.dll");
        var clearMethod = logEntries?.GetMethod("Clear", BindingFlags.Static | BindingFlags.Public);
        clearMethod?.Invoke(null, null);
    }
}
#endif