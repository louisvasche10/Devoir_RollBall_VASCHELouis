using System.IO;
using System.Linq;
using UnityEditor.SceneManagement;
using UnityEngine;

// TEMPORAIRE : photographie chaque segment (vue de poursuite + vue de haut) pour vérifier le rendu.
public static class SegmentSnapshot
{
    public static void Run()
    {
        EditorSceneManager.OpenScene("Assets/Scenes/Endless.unity");
        Camera cam = Object.FindObjectsByType<Camera>(FindObjectsSortMode.None).First(c => c.CompareTag("MainCamera"));
        cam.GetComponent<CameraFollow>().enabled = false;
        var segs = Object.FindObjectsByType<TrackSegment>(FindObjectsInactive.Include, FindObjectsSortMode.None).OrderBy(s => s.name).ToArray();
        string dir = Path.Combine(Path.GetTempPath(), "segshots");
        Directory.CreateDirectory(dir);
        foreach (TrackSegment s in segs)
        {
            Vector3 o = s.transform.position;
            float len = s.EndPosition.z - o.z;
            cam.fieldOfView = 60;
            Shot(cam, o + new Vector3(0, 9, -14), o + new Vector3(0, 0, 45), Path.Combine(dir, s.name + "_a.png"));
            Shot(cam, o + new Vector3(0, 9, len * 0.45f - 14), o + new Vector3(0, 0, len * 0.45f + 45), Path.Combine(dir, s.name + "_b.png"));
            Shot(cam, o + new Vector3(60, 160, len / 2), o + new Vector3(0, 0, len / 2), Path.Combine(dir, s.name + "_top.png"));
        }
    }

    static void Shot(Camera cam, Vector3 pos, Vector3 look, string file)
    {
        cam.transform.position = pos;
        cam.transform.LookAt(look);
        var rt = new RenderTexture(960, 540, 24);
        cam.targetTexture = rt;
        cam.farClipPlane = 2000;
        cam.Render();
        RenderTexture.active = rt;
        var tex = new Texture2D(960, 540, TextureFormat.RGB24, false);
        tex.ReadPixels(new Rect(0, 0, 960, 540), 0, 0);
        File.WriteAllBytes(file, tex.EncodeToPNG());
        RenderTexture.active = null;
        cam.targetTexture = null;
    }
}
