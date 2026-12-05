using System.Collections.Generic;
using System.Linq;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

// TEMPORAIRE : construit le segment de départ et les 10 segments dans la scène Endless
// à partir des plans de SegmentDesigns, en dupliquant les éléments déjà réglés du niveau.
public static class BuildSegments
{
    const string CanonPrefab = "Assets/Prefab/Canon.prefab";
    const string TeleporterPrefab = "Assets/Prefab/Teleporter.prefab";
    static readonly string[] DecorRoots = { "Cave Land", "River", "Low Poly House Environment", "IslandPhare" };
    // Segment qui reçoit chaque décor, et de quel côté (-1 gauche, 1 droite).
    static readonly (string seg, int side)[] DecorPlaces = { ("02_PetitSaut", -1), ("04_Teleporteur", -1), ("07_GrandSaut", 1), ("09_DoubleTeleporteur", 1) };

    static Dictionary<string, GameObject> templates;
    static GameObject canonBallPlus, canonBallMinus;

    public static void Run()
    {
        SetupCanonPrefab();

        var scene = EditorSceneManager.OpenScene("Assets/Scenes/Endless.unity");
        var roots = scene.GetRootGameObjects().ToDictionary(g => g.name.Trim(), g => g);
        GameObject oldTrack = roots["Track"];
        var all = oldTrack.GetComponentsInChildren<Transform>(true);
        GameObject T(string n) => all.First(t => t.name == n).gameObject;
        templates = new Dictionary<string, GameObject>
        {
            ["track"] = T("Long Straight (2)"), ["curb"] = T("Long Straight curb (1)"),
            ["spike"] = T("SpikeE (10)"), ["coin"] = T("Coin"), ["malus"] = T("Malus"), ["gem"] = T("BonusJump (1)"),
            ["accel"] = all.First(t => t.GetComponent<AcceleratorEffect>() != null).gameObject,
            ["trapS"] = T("TrapSideways"), ["trapF"] = T("TrapForward (1)"), ["wall"] = T("WallRideBoulie (4)"),
        };
        canonBallPlus = AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Prefab/CanonBallX+.prefab");
        canonBallMinus = AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Prefab/CanonBallX-.prefab");

        Transform player = Object.FindFirstObjectByType<PlayerMovement>().transform;
        float surfaceY = BoundsOf(templates["track"].transform).min.y;
        Vector3 origin = new Vector3(BoundsOf(templates["track"].transform).center.x, surfaceY, player.position.z - 8);

        var track = new GameObject("Track");
        var built = new List<TrackSegment>();
        Vector3 cursor = origin;
        foreach (SegmentDesign d in SegmentDesign.All())
        {
            TrackSegment seg = Build(d, track.transform, cursor);
            built.Add(seg);
            cursor = seg.EndPosition;
        }

        // Décor : déplacé à côté des segments choisis, sous la piste.
        foreach (var (name, place) in DecorRoots.Zip(DecorPlaces, (n, p) => (n, p)))
        {
            Transform d = oldTrack.GetComponentsInChildren<Transform>(true).First(t => t.name == name);
            TrackSegment seg = built.First(s => s.name == place.seg);
            d.SetParent(seg.transform, true);
            Bounds b = BoundsOf(d);
            float targetX = seg.transform.position.x + place.side * (40 + b.size.x / 2);
            float targetZ = seg.transform.position.z + (seg.EndPosition.z - seg.transform.position.z) / 2;
            d.position += new Vector3(targetX - b.center.x, seg.transform.position.y + 15 - b.max.y, targetZ - b.center.z);
            Debug.Log($"BUILD décor {name} -> {seg.name}");
        }

        var gen = track.AddComponent<TrackGenerator>();
        var so = new SerializedObject(gen);
        so.FindProperty("player").objectReferenceValue = player;
        so.FindProperty("startSegment").objectReferenceValue = built[0];
        var segs = so.FindProperty("segments");
        segs.arraySize = built.Count - 1;
        for (int i = 1; i < built.Count; i++) segs.GetArrayElementAtIndex(i - 1).objectReferenceValue = built[i];
        so.ApplyModifiedPropertiesWithoutUndo();

        Object.DestroyImmediate(oldTrack);
        if (roots.TryGetValue("Obstacle", out GameObject leftover)) Object.DestroyImmediate(leftover);
        EditorSceneManager.SaveScene(scene);
        Debug.Log("BUILD_DONE");
    }

    static TrackSegment Build(SegmentDesign d, Transform parent, Vector3 origin)
    {
        var root = new GameObject(d.name);
        root.transform.SetParent(parent);
        root.transform.position = origin;
        var pattern = new GameObject("Pattern");
        pattern.transform.SetParent(root.transform, false);
        // Le départ n'est jamais réutilisé : ses pièces restent hors pattern (toujours visibles).
        Transform items = d.difficulty == 0 ? root.transform : pattern.transform;

        foreach (SegmentDesign.Piece p in d.pieces)
        {
            Vector3 a = origin + p.a;
            switch (p.kind)
            {
                case SegmentDesign.Kind.Track: TrackPiece(root.transform, a, p.b.z - p.a.z, p.p1, 0); break;
                case SegmentDesign.Kind.Ramp: TrackPiece(root.transform, a, p.b.z - p.a.z, 1, p.p1); break;
                case SegmentDesign.Kind.Spike: Place("spike", items, a); break;
                case SegmentDesign.Kind.Coin: Place("coin", items, a + Vector3.up * 0.3f); break;
                case SegmentDesign.Kind.Malus: Place("malus", items, a + Vector3.up * 0.3f); break;
                case SegmentDesign.Kind.Gem: Place("gem", items, a + Vector3.up * 0.2f); break;
                case SegmentDesign.Kind.Accelerator:
                {
                    // Zone de déclenchement ramenée au niveau de la boule (elle était en haut de l'anneau).
                    GameObject g = Place("accel", items, a);
                    var box = g.GetComponent<BoxCollider>();
                    Vector3 c = BoundsOf(g.transform).center;
                    Vector3 local = g.transform.InverseTransformPoint(new Vector3(c.x, a.y + 0.8f, c.z));
                    box.center = local;
                    box.size = new Vector3(box.size.x, 4, 4);
                    break;
                }
                case SegmentDesign.Kind.TrapSideways:
                {
                    GameObject g = Clone("trapS", items);
                    g.transform.localScale = new Vector3(p.b.x, 3.6f, 1);
                    SetBottom(g, a);
                    Set(g.GetComponent<TrapSideways>(), "distance", p.p1, "speed", p.p2);
                    break;
                }
                case SegmentDesign.Kind.TrapForward:
                {
                    GameObject g = Clone("trapF", items);
                    g.transform.localRotation = Quaternion.identity;
                    g.transform.localScale = new Vector3(p.p1, 4, 1);
                    SetBottom(g, a);
                    break;
                }
                case SegmentDesign.Kind.CanonLeft: Canon(items, root.transform, a, true); break;
                case SegmentDesign.Kind.CanonRight: Canon(items, root.transform, a, false); break;
                case SegmentDesign.Kind.WallLeft: Wall(items, a, true); break;
                case SegmentDesign.Kind.WallRight: Wall(items, a, false); break;
                case SegmentDesign.Kind.Teleporter: Teleporter(items, a, origin + p.b); break;
            }
        }

        var end = new GameObject("End");
        end.transform.SetParent(root.transform);
        end.transform.position = origin + d.end;

        var seg = root.AddComponent<TrackSegment>();
        seg.difficulty = d.difficulty;
        var so = new SerializedObject(seg);
        so.FindProperty("endPoint").objectReferenceValue = end.transform;
        var pats = so.FindProperty("patterns");
        pats.arraySize = 1;
        pats.GetArrayElementAtIndex(0).objectReferenceValue = pattern;
        so.ApplyModifiedPropertiesWithoutUndo();
        Debug.Log($"BUILD {d.name}: {pattern.transform.childCount + (d.difficulty == 0 ? root.transform.childCount : 0)} objets");
        return seg;
    }

    // Piste : route + bordures, étirées à la bonne longueur. angle > 0 = rampe qui monte.
    static void TrackPiece(Transform parent, Vector3 start, float length, float width, float angle)
    {
        foreach (string key in new[] { "track", "curb" })
        {
            GameObject g = Clone(key, parent);
            Transform t = g.transform;
            t.localRotation = Quaternion.identity;
            Vector3 s = templates[key].transform.localScale;
            float perUnit = BoundsOf(templates[key].transform).size.z / s.z;
            t.localScale = new Vector3(s.x * width, s.y, length / perUnit);
            t.localRotation = Quaternion.Euler(-angle, 0, 0);
            Bounds b = BoundsOf(t);
            float y = key == "curb" ? start.y - 0.03f : start.y;
            t.position += new Vector3(start.x - b.center.x, y - b.min.y, start.z - b.min.z);
        }
    }

    static GameObject Place(string key, Transform parent, Vector3 bottomCenter)
    {
        GameObject g = Clone(key, parent);
        SetBottom(g, bottomCenter);
        return g;
    }

    static void Canon(Transform items, Transform segRoot, Vector3 at, bool left)
    {
        // Socle sous le canon, au bord de la piste.
        TrackPiece(segRoot, at + new Vector3(0, 0, -3), 6, 0.45f, 0);
        var g = (GameObject)PrefabUtility.InstantiatePrefab(AssetDatabase.LoadAssetAtPath<GameObject>(CanonPrefab), items);
        g.transform.rotation = Quaternion.Euler(0, left ? 0 : 180, 0);
        g.transform.position = at;
        var so = new SerializedObject(g.GetComponent<CanonController>());
        so.FindProperty("canonBallPrefab").objectReferenceValue = left ? canonBallPlus : canonBallMinus;
        so.ApplyModifiedPropertiesWithoutUndo();
    }

    static void Wall(Transform items, Vector3 at, bool left)
    {
        GameObject g = Clone("wall", items);
        Transform t = g.transform;
        // Côté droit : miroir exact du mur gauche (rotation inversée + échelle X négative).
        if (!left)
        {
            t.localRotation = Quaternion.Euler(0, 0, 360 - t.localEulerAngles.z);
            t.localScale = new Vector3(-t.localScale.x, t.localScale.y, t.localScale.z);
        }
        // Même placement que dans le niveau d'origine : centre à 8 m du milieu, base 2.5 m sous la piste.
        Bounds b = BoundsOf(t);
        t.position += new Vector3(at.x + (left ? -8f : 8f) - b.center.x, at.y - 2.52f - b.min.y, at.z - b.center.z);
    }
    static void Teleporter(Transform items, Vector3 portal, Vector3 destination)
    {
        var g = (GameObject)PrefabUtility.InstantiatePrefab(AssetDatabase.LoadAssetAtPath<GameObject>(TeleporterPrefab), items);
        g.transform.SetPositionAndRotation(destination + Vector3.up * 2, Quaternion.identity);
        Transform gate = g.GetComponentInChildren<TeleportPortal>(true).transform;
        gate.localRotation = Quaternion.identity;
        SetBottom(gate.gameObject, portal);
        Transform dest = g.transform.Find("DestinationTeleport");
        dest.position = destination;
        dest.rotation = Quaternion.identity;
        Bounds vis = g.GetComponent<Renderer>() ? g.GetComponent<Renderer>().bounds : default;
        Debug.Log($"BUILD téléporteur : sortie visuelle {vis.size}");
        if (vis.size.magnitude > 30) g.GetComponent<Renderer>().enabled = false;
    }

    static GameObject Clone(string key, Transform parent)
    {
        GameObject src = templates[key];
        GameObject g;
        GameObject prefab = PrefabUtility.GetCorrespondingObjectFromSource(src);
        if (prefab != null && PrefabUtility.IsAnyPrefabInstanceRoot(src))
        {
            g = (GameObject)PrefabUtility.InstantiatePrefab(prefab, parent);
            PrefabUtility.SetPropertyModifications(g, PrefabUtility.GetPropertyModifications(src));
            foreach (var added in PrefabUtility.GetAddedComponents(src))
            {
                Component c = g.AddComponent(added.instanceComponent.GetType());
                EditorUtility.CopySerialized(added.instanceComponent, c);
            }
        }
        else
        {
            g = Object.Instantiate(src, parent);
        }
        g.name = src.name.Split('(')[0].Trim();
        g.transform.SetParent(parent, false);
        g.transform.localRotation = src.transform.rotation;
        g.transform.localScale = src.transform.lossyScale;
        g.SetActive(true);
        return g;
    }

    static void SetBottom(GameObject g, Vector3 bottomCenter)
    {
        Bounds b = BoundsOf(g.transform);
        g.transform.position += new Vector3(bottomCenter.x - b.center.x, bottomCenter.y - b.min.y, bottomCenter.z - b.center.z);
    }

    static void Set(Object o, params object[] kv)
    {
        var so = new SerializedObject(o);
        for (int i = 0; i < kv.Length; i += 2) so.FindProperty((string)kv[i]).floatValue = (float)kv[i + 1];
        so.ApplyModifiedPropertiesWithoutUndo();
    }

    static Bounds BoundsOf(Transform t)
    {
        Renderer[] rs = t.GetComponentsInChildren<Renderer>(true);
        if (rs.Length == 0) return new Bounds(t.position, Vector3.zero);
        Bounds b = rs[0].bounds;
        foreach (Renderer r in rs) b.Encapsulate(r.bounds);
        return b;
    }

    // Canon : modèle Blender + point de sortie des boulets au bout du fût (vers +X).
    static void SetupCanonPrefab()
    {
        GameObject root = PrefabUtility.LoadPrefabContents(CanonPrefab);
        foreach (Transform c in root.transform.Cast<Transform>().ToList()) Object.DestroyImmediate(c.gameObject);
        if (root.GetComponent<MeshRenderer>()) Object.DestroyImmediate(root.GetComponent<MeshRenderer>());
        if (root.GetComponent<MeshFilter>()) Object.DestroyImmediate(root.GetComponent<MeshFilter>());
        root.transform.SetPositionAndRotation(Vector3.zero, Quaternion.identity);
        root.transform.localScale = Vector3.one;

        var fbx = AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Models/Canon.fbx");
        var model = (GameObject)PrefabUtility.InstantiatePrefab(fbx, root.transform);
        model.name = "Model";
        model.transform.localScale = Vector3.one * 1.3f;

        // Trouve le côté de la bouche (matériau Canon_Bouche) et tourne le modèle pour qu'elle regarde +X.
        var mr = model.GetComponentInChildren<MeshRenderer>();
        Mesh mesh = model.GetComponentInChildren<MeshFilter>().sharedMesh;
        int mouth = System.Array.FindIndex(mr.sharedMaterials, m => m.name.Contains("Bouche"));
        Vector3 mouthWorld = mr.transform.TransformPoint(mesh.GetSubMesh(mouth).bounds.center);
        if (mouthWorld.x < 0) model.transform.localRotation = Quaternion.Euler(0, 180, 0);
        Bounds b = BoundsOf(model.transform);
        model.transform.position += new Vector3(-b.center.x, -b.min.y, -b.center.z);
        b = BoundsOf(model.transform);
        mouthWorld = mr.transform.TransformPoint(mesh.GetSubMesh(mouth).bounds.center);

        var spawn = new GameObject("SpawnPoint").transform;
        spawn.SetParent(root.transform, false);
        spawn.position = mouthWorld + Vector3.right * 1.2f;

        var box = root.GetComponent<BoxCollider>();
        box.center = b.center;
        box.size = b.size;

        var so = new SerializedObject(root.GetComponent<CanonController>());
        so.FindProperty("canonBallSpawnPoint").objectReferenceValue = spawn;
        so.FindProperty("canonBallPrefab").objectReferenceValue = AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Prefab/CanonBallX+.prefab");
        so.ApplyModifiedPropertiesWithoutUndo();
        PrefabUtility.SaveAsPrefabAsset(root, CanonPrefab);
        PrefabUtility.UnloadPrefabContents(root);
        Debug.Log($"BUILD canon : bouche {mouthWorld}, taille {b.size}");
    }
}
