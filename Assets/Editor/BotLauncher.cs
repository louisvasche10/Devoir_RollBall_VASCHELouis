using UnityEditor;
using UnityEditor.SceneManagement;

// TEMPORAIRE : lance la scène Endless en mode jeu pour le robot de test (SegmentBot).
public static class BotLauncher
{
    public static void Run()
    {
        EditorSceneManager.OpenScene("Assets/Scenes/Endless.unity");
        EditorApplication.EnterPlaymode();
    }
}