using UnityEngine;

// Queue qui vise, en 3 temps lisibles, quand Boulie approche :
// 1. elle vise l'endroit droit devant Boulie où elle passera (pointillés blancs, la queue recule) ;
// 2. la visée se fige (trait rouge qui clignote) : c'est le moment de s'écarter ;
// 3. coup sec : la queue frappe et la boule blanche traverse la table le long du trait.
// La boule et sa traînée sont déjà dans le prefab (rien n'est créé).
public class QueueVise : MonoBehaviour
{
    [SerializeField] private Transform cue;
    [SerializeField] private Transform muzzle;
    [SerializeField] private LineRenderer aimLine;
    [SerializeField] private Transform ball;
    [SerializeField] private TrailRenderer ballTrail;
    [Tooltip("Angle de tir max (degrés, 0 = droit en travers de la table).")]
    [SerializeField] private float maxAngle = 35f;
    [Tooltip("La queue se réveille quand Boulie arrivera à sa hauteur à la fin de la visée, plus cette marge (m).")]
    [SerializeField] private float engageMargin = 6f;
    [SerializeField] private float length = 26f;
    [Tooltip("Durée totale de la visée, figée comprise.")]
    [SerializeField] private float aimTime = 1.4f;
    [Tooltip("Secondes avant le tir où la visée ne bouge plus.")]
    [SerializeField] private float lockTime = 0.5f;
    [SerializeField] private float pauseTime = 1.2f;
    [SerializeField] private float ballSpeed = 24f;
    [SerializeField] private Color aimColor = Color.white;
    [SerializeField] private Color lockColor = new Color(1f, 0.15f, 0.1f);

    private const float StrikeTime = 0.08f;
    private const float PullBack = 1.5f;

    private float timer;
    private bool engaged;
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
        engaged = false;
        aimLine.enabled = false;
        ball.gameObject.SetActive(false);
        cue.localPosition = cueRest;
    }

    private void Update()
    {
        if (!engaged)
        {
            float ahead = transform.position.z - player.position.z;
            // Un seul tir par passage, calé pour que la boule croise Boulie à hauteur de la queue.
            if (ahead > playerBody.linearVelocity.z * aimTime + engageMargin || ahead < -5f)
            {
                return;
            }
            engaged = true;
            timer = 0f;
        }

        timer += Time.deltaTime;
        float flyTime = length / ballSpeed;

        if (timer < aimTime)
        {
            bool locked = timer >= aimTime - lockTime;
            if (!locked)
            {
                Aim(aimTime - timer);
            }
            DrawLine(locked);
            cue.localPosition = cueRest - transform.InverseTransformVector(direction) * (timer / aimTime * PullBack);
            return;
        }

        float t = timer - aimTime;
        if (t < flyTime)
        {
            aimLine.enabled = false;
            // Coup sec : la queue part en avant d'un coup, puis revient au repos.
            float strike = Mathf.Clamp01(t / StrikeTime);
            float offset = Mathf.Lerp(-PullBack, 0.4f, strike) - (t > StrikeTime ? 0.4f * Mathf.Clamp01((t - StrikeTime) / 0.3f) : 0f);
            cue.localPosition = cueRest + transform.InverseTransformVector(direction) * offset;
            if (!ball.gameObject.activeSelf)
            {
                ball.position = muzzle.position;
                ballTrail.Clear();
                ball.gameObject.SetActive(true);
            }
            ball.position = muzzle.position + direction * (t * ballSpeed);
            return;
        }

        ball.gameObject.SetActive(false);
        cue.localPosition = cueRest;
        if (t > flyTime + pauseTime)
        {
            engaged = false;
        }
    }

    private void DrawLine(bool locked)
    {
        // Figée : trait rouge plein qui clignote. Sinon : pointillés de craie blanche.
        aimLine.enabled = !locked || Mathf.Repeat(timer * 8f, 1f) < 0.65f;
        aimLine.startColor = aimLine.endColor = locked ? lockColor : aimColor;
        aimLine.widthMultiplier = locked ? 0.7f : 0.35f;
        aimLine.textureScale = new Vector2(locked ? 0.001f : 0.5f, 1f);
        aimLine.SetPosition(0, muzzle.position);
        aimLine.SetPosition(1, muzzle.position + direction * length);
    }

    // Vise droit devant Boulie, là où elle sera quand la boule arrivera (tir dans 'untilShot' secondes).
    // Seule la vitesse vers l'avant compte : le trait ne saute pas quand Boulie bouge de côté.
    private void Aim(float untilShot)
    {
        // La piste avance en Z : la boule met environ |écart en X| / vitesse pour arriver dans la ligne de Boulie.
        float flight = Mathf.Abs(player.position.x - muzzle.position.x) / ballSpeed;
        Vector3 predicted = player.position + Vector3.forward * (playerBody.linearVelocity.z * (untilShot + flight));
        // En local, avec l'échelle : le bon sens est gardé dans un segment en miroir.
        Vector3 local = transform.InverseTransformVector(predicted - muzzle.position);
        float angle = Mathf.Clamp(Mathf.Atan2(-local.z, Mathf.Abs(local.x)) * Mathf.Rad2Deg, -maxAngle, maxAngle);
        Vector3 localDirection = Quaternion.Euler(0f, angle, 0f) * Vector3.right;
        direction = transform.TransformVector(localDirection).normalized;
        // Le modèle de queue a la pointe à l'origine et le talon vers +X : le talon part à l'opposé du tir.
        cue.localRotation = Quaternion.LookRotation(localDirection) * Quaternion.Euler(0f, 90f, 0f);
    }
}
