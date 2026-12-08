using System.Collections.Generic;
using TMPro;
using UnityEngine;

// Textes du HUD : grosses annonces (STRIKE !) et conseils pour débuter.
// Un conseil apparaît quand l'objet concerné arrive devant Boulie, seulement les 2 premières fois de toute la vie du joueur.
public class Announcer : MonoBehaviour
{
    [SerializeField] private TMP_Text announceText;
    [SerializeField] private TMP_Text hintText;
    [Tooltip("Distance devant Boulie à laquelle un conseil s'affiche.")]
    [SerializeField] private float hintDistance = 32f;
    [SerializeField] private int timesShown = 2;

    private static Announcer instance;
    private Transform player;
    private float announceUntil, hintUntil, nextScan;
    private readonly HashSet<string> shownThisRun = new HashSet<string>();

    private void Awake()
    {
        instance = this;
        player = FindFirstObjectByType<PlayerMovement>().transform;
        announceText.text = "";
        hintText.text = "";
    }

    private void Start()
    {
        Hint("controles", "Flèches  ou  Q / D  pour tourner");
    }

    public static void Show(string message, Color color)
    {
        if (instance == null)
        {
            return;
        }

        instance.announceText.text = message;
        instance.announceText.color = color;
        instance.announceText.transform.localScale = Vector3.one * 1.4f;
        instance.announceUntil = Time.unscaledTime + 1.4f;
    }

    // Affiche le conseil s'il n'a pas encore été vu assez de fois.
    public static void Hint(string key, string message)
    {
        if (instance == null || instance.shownThisRun.Contains(key))
        {
            return;
        }

        string prefKey = "Hint_" + key;
        int seen = PlayerPrefs.GetInt(prefKey, 0);
        if (seen >= instance.timesShown)
        {
            return;
        }

        instance.shownThisRun.Add(key);
        PlayerPrefs.SetInt(prefKey, seen + 1);
        instance.hintText.text = message;
        instance.hintUntil = Time.unscaledTime + 3.5f;
    }

    private void Update()
    {
        Transform t = announceText.transform;
        t.localScale = Vector3.Lerp(t.localScale, Vector3.one, 10f * Time.unscaledDeltaTime);
        if (Time.unscaledTime > announceUntil)
        {
            announceText.text = "";
        }
        if (Time.unscaledTime > hintUntil)
        {
            hintText.text = "";
        }

        // Cherche 4 fois par seconde un objet à expliquer devant Boulie.
        if (Time.unscaledTime < nextScan || Time.unscaledTime < hintUntil)
        {
            return;
        }
        nextScan = Time.unscaledTime + 0.25f;
        foreach (HintTrigger h in HintTrigger.Active)
        {
            Vector3 d = h.transform.position - player.position;
            if (d.z > 4f && d.z < hintDistance && Mathf.Abs(d.x) < 14f)
            {
                Hint(h.Key, h.Message);
                return;
            }
        }
    }
}
