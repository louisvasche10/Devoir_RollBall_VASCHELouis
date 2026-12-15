using UnityEngine;

// Queue qui vise : pendant 'aimTime', la queue suit Boulie (là où elle sera quand la boule arrivera)
// et un trait rouge montre la trajectoire ; la visée se fige juste avant le tir pour laisser esquiver.
// Puis la queue frappe une boule rouge qui traverse la table le long du trait. La boule est déjà dans le prefab (rien n'est créé).
public class QueueVise : MonoBehaviour
{
    [SerializeField] private Transform cue;
    [SerializeField] private Transform muzzle;
    [SerializeField] private LineRenderer aimLine;
    [SerializeField] private Transform ball;
    [Tooltip("Angle de tir max (degrés, 0 = droit en travers de la table).")]
    [SerializeField] private float maxAngle = 35f;
    [Tooltip("Secondes avant le tir où la visée ne bouge plus.")]
    [SerializeField] private float lockTime = 0.35f;
    [SerializeField] private float length = 26f;
    [SerializeField] private float aimTime = 1.2f;
    [SerializeField] private float pauseTime = 1.6f;
    [SerializeField] private float ballSpeed = 24f;

    private float timer;
    private Vector3 direction;
    private Vector3 cueRest;
    private Transform player;
    private Rigidbody playerBody;

    private void Awake()
    {
        cueRest = cue.localPosition;
        playerBody = FindFirstObjectByType<PlayerMovement>().GetComponent<Rigidbody>();
        player = playerBody.transform;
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
            if (timer < pauseTime + aimTime - lockTime)
            {
                Aim(pauseTime + aimTime - timer);
            }
            aimLine.enabled = true;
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

    // Vise l'endroit où sera Boulie quand la boule l'atteindra (tir dans 'untilShot' secondes).
    private void Aim(float untilShot)
    {
        Vector3 toPlayer = player.position - muzzle.position;
        Vector3 predicted = player.position + playerBody.linearVelocity * (untilShot + toPlayer.magnitude / ballSpeed);
        // En local, avec l'échelle : le bon sens est gardé dans un segment en miroir.
        Vector3 local = transform.InverseTransformVector(predicted - muzzle.position);
        float angle = Mathf.Clamp(Mathf.Atan2(-local.z, Mathf.Abs(local.x)) * Mathf.Rad2Deg, -maxAngle, maxAngle);
        Vector3 localDirection = Quaternion.Euler(0f, angle, 0f) * Vector3.right;
        direction = transform.TransformVector(localDirection).normalized;
        // Le modèle de queue a la pointe à l'origine et le talon vers +X : le talon part à l'opposé du tir.
        cue.localRotation = Quaternion.LookRotation(localDirection) * Quaternion.Euler(0f, 90f, 0f);
    }
}
