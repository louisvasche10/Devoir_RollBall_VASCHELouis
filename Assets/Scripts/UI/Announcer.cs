using TMPro;
using UnityEngine;

// Grosses annonces du HUD (STRIKE !, +1 SAUT) et suivi des marques à la craie dépassées par Boulie.
public class Announcer : MonoBehaviour
{
    [SerializeField] private TMP_Text announceText;

    private static Announcer instance;
    private Transform player;
    private float announceUntil, nextScan;

    private void Awake()
    {
        instance = this;
        player = FindFirstObjectByType<PlayerMovement>().transform;
        announceText.text = "";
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

    private void Update()
    {
        Transform t = announceText.transform;
        t.localScale = Vector3.Lerp(t.localScale, Vector3.one, 10f * Time.unscaledDeltaTime);
        if (Time.unscaledTime > announceUntil)
        {
            announceText.text = "";
        }

        if (Time.unscaledTime < nextScan)
        {
            return;
        }
        nextScan = Time.unscaledTime + 0.25f;
        foreach (HintTrigger h in HintTrigger.Active)
        {
            if (player.position.z > h.transform.position.z)
            {
                h.Passed();
            }
        }
    }
}
