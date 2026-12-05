using System.Linq;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

// Script de nettoyage à usage unique (supprimé après passage) : il ne crée aucun objet,
// il retire seulement ce qui référence les anciens scripts et prefabs de niveaux.
public static class TempCleanup
{
    private static readonly string[] LevelRootsToDelete =
        { "DeadZone", "Finish", "LevelTransitionManager", "RaceManager", "flag" };

    public static void Run()
    {
        CleanPrefabs();
        CleanEndlessScene();

        EditorBuildSettings.scenes = new[]
        {
            new EditorBuildSettingsScene("Assets/Scenes/MainMenu.unity", true),
            new EditorBuildSettingsScene("Assets/Scenes/Endless.unity", true),
        };

        AssetDatabase.SaveAssets();
        Debug.Log("CLEANUP_DONE");
    }

    private static void CleanPrefabs()
    {
        foreach (string guid in AssetDatabase.FindAssets("t:Prefab", new[] { "Assets/Prefab" }))
        {
            string path = AssetDatabase.GUIDToAssetPath(guid);
            GameObject root = PrefabUtility.LoadPrefabContents(path);

            foreach (Transform t in root.GetComponentsInChildren<Transform>(true))
            {
                int n = GameObjectUtility.RemoveMonoBehavioursWithMissingScript(t.gameObject);
                if (n > 0) Debug.Log("CLEANUP " + path + " : " + n + " script(s) manquant(s) retiré(s) sur " + t.name);
            }

            PrefabUtility.SaveAsPrefabAsset(root, path);
            PrefabUtility.UnloadPrefabContents(root);
        }
    }

    private static void CleanEndlessScene()
    {
        var scene = EditorSceneManager.OpenScene("Assets/Scenes/Endless.unity");

        foreach (GameObject root in scene.GetRootGameObjects())
        {
            if (LevelRootsToDelete.Contains(root.name.Trim()))
            {
                Debug.Log("CLEANUP scène : supprime " + root.name);
                Object.DestroyImmediate(root);
            }
        }

        // Instances de prefabs supprimés (pont, téléporteur, arrivée...).
        foreach (GameObject root in scene.GetRootGameObjects())
        {
            foreach (Transform t in root.GetComponentsInChildren<Transform>(true).ToArray())
            {
                if (t == null) continue;
                GameObject go = t.gameObject;

                if (PrefabUtility.IsPrefabAssetMissing(go) && PrefabUtility.IsOutermostPrefabInstanceRoot(go))
                {
                    Debug.Log("CLEANUP scène : supprime prefab manquant " + go.name);
                    Object.DestroyImmediate(go);
                }
            }
        }

        foreach (GameObject root in scene.GetRootGameObjects())
        {
            foreach (Transform t in root.GetComponentsInChildren<Transform>(true))
            {
                if (PrefabUtility.IsPartOfPrefabInstance(t.gameObject)) continue;
                int n = GameObjectUtility.RemoveMonoBehavioursWithMissingScript(t.gameObject);
                if (n > 0) Debug.Log("CLEANUP scène : " + n + " script(s) manquant(s) retiré(s) sur " + t.name);
            }
        }

        EditorSceneManager.SaveScene(scene);
    }
}
