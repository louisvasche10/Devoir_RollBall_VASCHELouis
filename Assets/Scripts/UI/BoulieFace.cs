using UnityEngine;
using UnityEngine.UI;

// Visage de Boulie dans le HUD : il réagit à ce qui se passe (peur, joie, vertige, mort).
public class BoulieFace : MonoBehaviour
{
    [SerializeField] private Image face;
    [SerializeField] private Sprite normal;
    [SerializeField] private Sprite happy;
    [SerializeField] private Sprite scared;
    [SerializeField] private Sprite dizzy;
    [SerializeField] private Sprite dead;
    [Tooltip("Un obstacle mortel à moins de cette distance devant Boulie lui fait peur.")]
    [SerializeField] private float fearDistance = 14f;

    private static BoulieFace instance;
    private Transform player;
    private Sprite mood;
    private float moodUntil, nextScan;
    private bool isScared;

    private void Awake()
    {
        instance = this;
        player = FindFirstObjectByType<PlayerMovement>().transform;
        face.sprite = normal;
    }

    public static void Happy() => instance?.SetMood(instance.happy, 0.7f);
    public static void Dizzy() => instance?.SetMood(instance.dizzy, 1f);

    private void SetMood(Sprite sprite, float duration)
    {
        mood = sprite;
        moodUntil = Time.time + duration;
    }

    private void Update()
    {
        if (GameManager.Instance != null && GameManager.Instance.IsGameOver)
        {
            face.sprite = dead;
            return;
        }

        if (Time.time >= nextScan)
        {
            nextScan = Time.time + 0.2f;
            isScared = false;
            foreach (DeathTriggerEffect d in DeathTriggerEffect.Active)
            {
                Vector3 delta = d.transform.position - player.position;
                if (delta.z > 0f && delta.z < fearDistance && Mathf.Abs(delta.x) < 4f && Mathf.Abs(delta.y) < 3f)
                {
                    isScared = true;
                    break;
                }
            }
        }

        face.sprite = Time.time < moodUntil ? mood : isScared ? scared : normal;
    }
}
