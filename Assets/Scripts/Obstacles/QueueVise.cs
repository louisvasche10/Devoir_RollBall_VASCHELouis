using UnityEngine;

// Queue qui vise : un trait rouge montre la trajectoire pendant 'aimTime', la queue recule,
// puis frappe une boule rouge qui traverse la table le long du trait. La boule est déjà dans le prefab (rien n'est créé).
public class QueueVise : MonoBehaviour
{
    [SerializeField] private Transform cue;
    [SerializeField] private Transform muzzle;
    [SerializeField] private LineRenderer aimLine;
    [SerializeField] private Transform ball;
    [Tooltip("Angles de tir possibles (degrés, 0 = droit en travers de la table).")]
    [SerializeField] private float[] angles = { -25f, 0f, 25f };
    [SerializeField] private float length = 26f;
    [SerializeField] private float aimTime = 1.2f;
    [SerializeField] private float pauseTime = 1.6f;
    [SerializeField] private float ballSpeed = 24f;

    private float timer;
    private Vector3 direction;
    private Vector3 cueRest;

    private void Awake()
    {
        cueRest = cue.localPosition;
    }

    private void OnEnable()
    {
        timer = Random.Range(0f, pauseTime);
        aimLine.enabled = false;
        ball.gameObject.SetActive(false);
    }

    private void Update()
    {
        timer += Time.deltaTime;
        float flyTime = length / ballSpeed;

        if (timer < pauseTime)
        {
            return;
        }

        if (timer < pauseTime + aimTime)
        {
            if (!aimLine.enabled)
            {
                // Choisit un angle ; TransformVector (avec l'échelle) garde le bon sens dans un segment en miroir.
                float angle = angles[Random.Range(0, angles.Length)];
                Vector3 localDirection = Quaternion.Euler(0f, angle, 0f) * Vector3.right;
                direction = transform.TransformVector(localDirection).normalized;
                // Le modèle de queue a la pointe à l'origine et le talon vers +X : le talon part à l'opposé du tir.
                // En local : le miroir du segment retourne aussi la queue.
                cue.localRotation = Quaternion.LookRotation(localDirection) * Quaternion.Euler(0f, 90f, 0f);
                aimLine.enabled = true;
            }
            aimLine.SetPosition(0, muzzle.position);
            aimLine.SetPosition(1, muzzle.position + direction * length);
            float pull = (timer - pauseTime) / aimTime;
            cue.localPosition = cueRest - transform.InverseTransformVector(direction) * pull * 1.5f;
            return;
        }

        float t = timer - pauseTime - aimTime;
        if (t < flyTime)
        {
            aimLine.enabled = false;
            cue.localPosition = cueRest;
            ball.gameObject.SetActive(true);
            ball.position = muzzle.position + direction * (t * ballSpeed);
            return;
        }

        ball.gameObject.SetActive(false);
        timer = 0f;
    }
}
