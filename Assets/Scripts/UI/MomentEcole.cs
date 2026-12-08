using TMPro;
using UnityEngine;

// "Moment d'école" : la première fois qu'une règle impossible à deviner compte (boost contre les quilles, saut),
// le jeu passe au ralenti et la touche s'affiche à côté de Boulie. Le jeu repart dès qu'on appuie.
public class MomentEcole : MonoBehaviour
{
    [SerializeField] private RectTransform prompt;
    [SerializeField] private TMP_Text keyText;
    [SerializeField] private TMP_Text captionText;
    [SerializeField] private float slowFactor = 0.1f;
    [Tooltip("Durée max du ralenti (secondes réelles) si le joueur n'appuie pas.")]
    [SerializeField] private float maxSeconds = 6f;

    // Multiplie la vitesse du jeu (lu par GameManager).
    public static float Slow { get; private set; } = 1f;

    public static readonly string[] Lessons = { "maj", "espace" };

    private Transform player;
    private PlayerBoostSpace dash;
    private Camera cam;
    private string lesson;
    private KeyCode waitKey;
    private float until;

    private void Awake()
    {
        Slow = 1f;
        PlayerMovement pm = FindFirstObjectByType<PlayerMovement>();
        player = pm.transform;
        dash = pm.GetComponent<PlayerBoostSpace>();
        cam = Camera.main;
        prompt.gameObject.SetActive(false);
    }

    private static bool Done(string name) => PlayerPrefs.GetInt("Ecole_" + name, 0) == 1;

    private void Update()
    {
        if (GameManager.Instance.IsGameOver)
        {
            End(false);
            return;
        }

        if (lesson != null)
        {
            prompt.position = cam.WorldToScreenPoint(player.position + Vector3.up * 1.2f) + new Vector3(170f, 40f, 0f);
            if (Input.GetKeyDown(waitKey))
            {
                End(true);
            }
            else if (Time.unscaledTime > until)
            {
                End(false);
            }
            return;
        }

        if (!Done("maj") && dash.BoostAmount >= 1f && !dash.IsBoosting && PinsAhead())
        {
            Begin("maj", KeyCode.LeftShift, "Maj", "fonce dedans !");
        }
        // Le saut s'apprend quand il sert : un saut en réserve et un obstacle ou un trou juste devant.
        else if (!Done("espace") && PlayerJump.JumpCount > 0 && JumpUseful())
        {
            Begin("espace", KeyCode.Space, "Espace", "saute !");
        }
    }

    private bool PinsAhead()
    {
        foreach (DeathTriggerEffect d in DeathTriggerEffect.Active)
        {
            Vector3 delta = d.transform.position - player.position;
            if (d.GetComponent<Quille>() != null && delta.z > 9f && delta.z < 16f && Mathf.Abs(delta.x) < 5f && Mathf.Abs(delta.y) < 3f)
            {
                return true;
            }
        }
        return false;
    }

    private bool JumpUseful()
    {
        Vector3 p = player.position;
        if (!Physics.Raycast(p + new Vector3(0f, 1f, 10f), Vector3.down, 4f, ~0, QueryTriggerInteraction.Ignore))
        {
            return true;
        }
        foreach (DeathTriggerEffect d in DeathTriggerEffect.Active)
        {
            Vector3 delta = d.transform.position - p;
            if (delta.z > 8f && delta.z < 14f && Mathf.Abs(delta.x) < 2.5f && Mathf.Abs(delta.y) < 3f)
            {
                return true;
            }
        }
        return false;
    }

    private void Begin(string name, KeyCode key, string label, string caption)
    {
        lesson = name;
        waitKey = key;
        keyText.text = label;
        captionText.text = caption;
        until = Time.unscaledTime + maxSeconds;
        Slow = slowFactor;
        prompt.gameObject.SetActive(true);
    }

    // Leçon réussie = touche appuyée : elle ne revient plus. Sinon elle reviendra à la prochaine occasion.
    private void End(bool success)
    {
        if (lesson == null)
        {
            return;
        }
        if (success)
        {
            PlayerPrefs.SetInt("Ecole_" + lesson, 1);
        }
        lesson = null;
        Slow = 1f;
        prompt.gameObject.SetActive(false);
    }
}
