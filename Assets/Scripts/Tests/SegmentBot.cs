using System.Collections;
using System.Linq;
using System.Reflection;
using UnityEngine;

// TEMPORAIRE : robot qui joue chaque segment en suivant le chemin prévu dans SegmentDesigns,
// avec la vraie physique, pour vérifier qu'il est faisable. Lancé seulement avec -segmentBot.
[DefaultExecutionOrder(1000)]
public class SegmentBot : MonoBehaviour
{
    const BindingFlags F = BindingFlags.Instance | BindingFlags.NonPublic | BindingFlags.Public;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
    static void Boot()
    {
        if (System.Environment.GetCommandLineArgs().Contains("-segmentBot")) new GameObject("SegmentBot").AddComponent<SegmentBot>();
    }

    PlayerInput input; Rigidbody rb; PlayerJump jump;
    float targetX; bool steering;

    IEnumerator Start()
    {
        yield return null;
        int wallet = PlayerPrefs.GetInt("WalletCoins", 0), best = PlayerPrefs.GetInt("BestScore", 0);
        FindFirstObjectByType<TrackGenerator>().enabled = false;
        GameManager gm = GameManager.Instance;
        gm.enabled = false;
        foreach (var hud in FindObjectsByType<GameOverHud>(FindObjectsSortMode.None)) hud.enabled = false;
        PlayerMovement pm = FindFirstObjectByType<PlayerMovement>();
        input = pm.GetComponent<PlayerInput>(); rb = pm.GetComponent<Rigidbody>(); jump = pm.GetComponent<PlayerJump>();
        var segs = FindObjectsByType<TrackSegment>(FindObjectsInactive.Include, FindObjectsSortMode.None);
        var designs = SegmentDesign.All();
        string only = System.Environment.GetEnvironmentVariable("BOT_ONLY");

        foreach (float speed in new[] { 1f, 1.6f })
        foreach (SegmentDesign d in designs)
        {
            if (!string.IsNullOrEmpty(only) && !d.name.Contains(only)) continue;
            for (int attempt = 1; attempt <= 3; attempt++)
            {
                foreach (var s in segs) s.gameObject.SetActive(false);
                TrackSegment seg = segs.First(s => s.name == d.name);
                Vector3 o = new Vector3(0, 100, 20000);
                rb.position = o + new Vector3(d.path[0].y, 0.6f, 1); rb.linearVelocity = Vector3.zero;
                yield return new WaitForFixedUpdate();
                seg.transform.position = o;
                seg.gameObject.SetActive(true);
                seg.Randomize(true);
                foreach (var ball in FindObjectsByType<CanonBall>(FindObjectsSortMode.None)) Destroy(ball.gameObject);
                typeof(GameManager).GetField("<IsGameOver>k__BackingField", F).SetValue(gm, false);
                PlayerJump.ResetJumps();
                Time.timeScale = speed;
                rb.position = o + new Vector3(d.path[0].y, 0.6f, 1);
                rb.linearVelocity = new Vector3(0, 0, 15); rb.angularVelocity = Vector3.zero;
                yield return new WaitForFixedUpdate();

                int nextJump = 0; float t0 = Time.time; string result = null; float airStart = -1; string flights = "";
                bool wasGrounded = true, boostLogged = false;
                steering = true;
                while (result == null)
                {
                    Vector3 l = rb.position - o;
                    targetX = PathX(d, l.z);
                    bool grounded = Physics.Raycast(rb.position, Vector3.down, 0.8f);
                    if (!grounded && wasGrounded) airStart = l.z;
                    if (grounded && !wasGrounded && airStart >= 0 && l.z - airStart > 8) flights += $" vol {airStart:F0}->{l.z:F0}";
                    wasGrounded = grounded;
                    if (nextJump < d.jumps.Count && l.z >= d.jumps[nextJump] && grounded)
                    {
                        if (PlayerJump.JumpCount > 0) typeof(PlayerJump).GetMethod("Jump", F).Invoke(jump, null);
                        else Debug.Log($"BOT {d.name}: pas de saut disponible à z={l.z:F0}");
                        nextJump++;
                    }
                    if (!boostLogged && rb.GetComponent<PlayerBoost>().IsBoosting) { boostLogged = true; flights += $" boost@{l.z:F0}"; }
                    if (gm.IsGameOver)
                    {
                        var hits = FindObjectsByType<Collider>(FindObjectsSortMode.None).Where(c => c.isTrigger && c.GetComponent<DeathTriggerEffect>() && c.bounds.SqrDistance(rb.position) < 4).Select(c => $"{c.transform.parent?.name}/{c.name} min{c.bounds.min - o} max{c.bounds.max - o}");
                        result = $"MORT ({string.Join(" ; ", hits)})";
                    }
                    else if (l.y < Mathf.Min(0, d.end.y) - 3) result = "CHUTE";
                    else if (l.z >= d.end.z) result = Mathf.Abs(l.x - d.end.x) < 7 ? "OK" : $"BOUT DECALE x={l.x:F1}";
                    else if (Time.time - t0 > 60) result = "BLOQUE";
                    if (result != null)
                    {
                        Debug.Log($"BOT {d.name} x{speed} essai {attempt}: {result} à ({l.x:F1}, {l.y:F1}, {l.z:F0}){flights}");
                        break;
                    }
                    yield return null;
                }
                steering = false;
                if (result == "OK") break;
            }
        }
        // Le robot ne doit pas toucher à la cagnotte ni au record du joueur.
        PlayerPrefs.SetInt("WalletCoins", wallet); PlayerPrefs.SetInt("BestScore", best); PlayerPrefs.Save();
        Debug.Log("BOT_DONE");
#if UNITY_EDITOR
        UnityEditor.EditorApplication.Exit(0);
#endif
    }

    // Après PlayerInput.Update : impose la direction (gauche/droite tout ou rien, comme le clavier).
    void Update()
    {
        if (!steering) return;
        float dx = targetX - (rb.position.x - 0);
        float dir = Mathf.Abs(dx - 0) < 0.35f ? 0 : Mathf.Sign(dx);
        typeof(PlayerInput).GetField("<HorizontalInput>k__BackingField", F).SetValue(input, dir);
    }

    static float PathX(SegmentDesign d, float z)
    {
        var p = d.path;
        if (z <= p[0].x) return p[0].y;
        for (int i = 1; i < p.Count; i++)
            if (z <= p[i].x) return Mathf.Lerp(p[i - 1].y, p[i].y, (z - p[i - 1].x) / Mathf.Max(0.01f, p[i].x - p[i - 1].x));
        return p[p.Count - 1].y;
    }
}
