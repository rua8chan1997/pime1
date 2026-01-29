using UnityEngine;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine.SceneManagement;
using Unity.VisualScripting;

public class SceneAutoLoader : EditorWindow
{
    private const string PlayScenePathKey = "SceneAutoLoader.PlayScenePath";
    private const string OriginalScenePathKey = "SceneAutoLoader.OriginalScenePath";
    private const string IsTestModeKey = "SceneAutoLoader.IsTestMode";

    private static string SceneToPlayPath
    {
        get => EditorPrefs.GetString(PlayScenePathKey, "");
        set => EditorPrefs.SetString(PlayScenePathKey, value);
    }

    private static string OriginalScenePath
    {
        get => EditorPrefs.GetString(OriginalScenePathKey, "");
        set => EditorPrefs.SetString(OriginalScenePathKey, value);
    }

    private static bool IsTestMode
    {
        get => EditorPrefs.GetBool(IsTestModeKey, false);
        set => EditorPrefs.SetBool(IsTestModeKey, value);
    }

    [MenuItem("Tools/LoadSceneOnPlay")]
    public static void ShowWindow()
    {
        GetWindow<SceneAutoLoader>("Load Scene On Play Settings");
    }

    [MenuItem("Tools/Toggle Scene Auto Loader Mode %&c")]
    private static void ToggleSceneAutoLoaderMode()
    {
        IsTestMode = !IsTestMode;
    }

    private void OnGUI()
    {
        GUILayout.Label("Scene Auto Loader Configuration", EditorStyles.boldLabel);

        GUILayout.Space(10);

        // Mode Selection
        GUILayout.Label("Play Mode Selection", EditorStyles.boldLabel);
        bool currentTestMode = IsTestMode;
        bool newTestMode = EditorGUILayout.Toggle("Test Mode (Play Current Scene)", currentTestMode);
        
        if (newTestMode != currentTestMode)
        {
            IsTestMode = newTestMode;
            EditorPrefs.SetBool(IsTestModeKey, newTestMode);
        }

        if (IsTestMode)
        {
            EditorGUILayout.HelpBox("Test Mode: Will play the current scene immediately without switching to loading scene.", MessageType.Info);
        }
        else
        {
            EditorGUILayout.HelpBox("Play Mode: Will switch to the specified loading scene before playing.", MessageType.Info);
        }

        GUILayout.Space(10);

        // Scene Path Configuration (only show when not in test mode)
        if (!IsTestMode)
        {
            GUILayout.Label("Loading Scene Configuration", EditorStyles.boldLabel);
            
            string currentSceneToPlayPath = SceneToPlayPath;
            string newSceneToPlayPath = EditorGUILayout.TextField("Scene to Play on Start", currentSceneToPlayPath);

            if (newSceneToPlayPath != currentSceneToPlayPath)
            {
                SceneToPlayPath = newSceneToPlayPath;
                EditorPrefs.SetString(PlayScenePathKey, newSceneToPlayPath);
            }
            
            GUILayout.Space(5);
            EditorGUILayout.HelpBox("Enter the path to the scene you want to load when Play is pressed (e.g., Assets/Scenes/MyPlayScene.unity).", MessageType.Info);

            GUILayout.Space(10);

            if (GUILayout.Button("Set Current Scene as Play Scene"))
            {
                string activeScenePath = SceneManager.GetActiveScene().path;
                if (!string.IsNullOrEmpty(activeScenePath))
                {
                    SceneToPlayPath = activeScenePath;
                    EditorPrefs.SetString(PlayScenePathKey, activeScenePath);
                    Repaint();
                }
                else
                {
                    Debug.LogWarning("Scene Auto Loader: Current scene is not saved or is a new unsaved scene. Please save it first.");
                }
            }
            
            GUILayout.Space(10);
            if (GUILayout.Button("Clear Play Scene Setting"))
            {
                SceneToPlayPath = "";
                EditorPrefs.DeleteKey(PlayScenePathKey);
                Repaint();
            }
        }

        GUILayout.Space(20);

        // Status Information
        GUILayout.Label("Current Status", EditorStyles.boldLabel);
        EditorGUILayout.LabelField("Mode:", IsTestMode ? "Test Mode" : "Play Mode");
        
        if (!IsTestMode)
        {
            EditorGUILayout.LabelField("Current Play Scene:", string.IsNullOrEmpty(SceneToPlayPath) ? "Not Set" : SceneToPlayPath);
        }
        
        EditorGUILayout.LabelField("Original Scene (on last play):", string.IsNullOrEmpty(OriginalScenePath) ? "N/A" : OriginalScenePath);
    }

    [InitializeOnLoadMethod]
    private static void Initialize()
    {
        EditorApplication.playModeStateChanged += OnPlayModeStateChanged;
    }

    private static void OnPlayModeStateChanged(PlayModeStateChange state)
    {
        // If in test mode, don't do any scene switching
        if (IsTestMode)
        {
            return;
        }

        string sceneToPlay = SceneToPlayPath;

        if (string.IsNullOrEmpty(sceneToPlay))
        {
            return;
        }

        switch (state)
        {
            case PlayModeStateChange.ExitingEditMode:
                if (EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo())
                {
                    string currentScenePath = SceneManager.GetActiveScene().path;
                    if (!string.IsNullOrEmpty(currentScenePath))
                    {
                        OriginalScenePath = currentScenePath;
                    } else {
                        OriginalScenePath = ""; 
                        Debug.LogWarning("Scene Auto Loader: Current scene is unsaved. Will not be able to return to it automatically.");
                    }

                    if (OriginalScenePath != sceneToPlay)
                    {
                        try
                        {
                            EditorSceneManager.OpenScene(sceneToPlay, OpenSceneMode.Single);
                        }
                        catch (System.ArgumentException ex)
                        {
                            Debug.LogError($"Scene Auto Loader: Could not load scene at path '{sceneToPlay}'. Make sure the path is correct and the scene exists. Error: {ex.Message}");
                            EditorApplication.isPlaying = false; 
                        }
                    }
                }
                else
                {
                    EditorApplication.isPlaying = false;
                }
                break;

            case PlayModeStateChange.EnteredEditMode:
                string originalScene = OriginalScenePath;
                if (!string.IsNullOrEmpty(originalScene))
                {
                    if (SceneManager.GetActiveScene().path == sceneToPlay)
                    {
                        try
                        {
                            EditorSceneManager.OpenScene(originalScene, OpenSceneMode.Single);
                        }
                        catch (System.ArgumentException ex)
                        {
                            Debug.LogError($"Scene Auto Loader: Could not load original scene at path '{originalScene}'. Error: {ex.Message}");
                        }
                    }
                    OriginalScenePath = "";
                }
                break;
        }
    }
} 