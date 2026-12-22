using UnityEngine;

public class PlayerBoost : MonoBehaviour
{
    [Header("Accélérateur")]
    [SerializeField] private float acceleratorBoostForce = 78f;
    [SerializeField] private float acceleratorBoostDuration = 4f;
    [Tooltip("Lignes de vitesse sur les côtés de l'écran (enfant de la caméra), pendant le boost.")]
    [SerializeField] private ParticleSystem speedLines;

    private Rigidbody rb;
    private float boostTimer;

    public bool IsBoosting { get; private set; }

    private void Awake()
    {
        rb = GetComponent<Rigidbody>();
    }

    private void Update()
    {
        if (boostTimer > 0f)
        {
            boostTimer -= Time.deltaTime;

            if (boostTimer <= 0f)
            {
                IsBoosting = false;
            }
        }

        if (speedLines != null && speedLines.isEmitting != IsBoosting)
        {
            if (IsBoosting)
            {
                speedLines.Play();
            }
            else
            {
                speedLines.Stop();
            }
        }
    }

    // En boost (~90 m/s), la boule avance de ~2 m par pas de physique et peut passer par-dessus le trigger d'une poche
    // sans le toucher : on balaie le trajet du prochain pas pour ne pas la rater.
    private void FixedUpdate()
    {
        Vector3 step = rb.linearVelocity * Time.fixedDeltaTime;
        if (!IsBoosting || step.sqrMagnitude < 0.0001f)
        {
            return;
        }

        RaycastHit[] hits = Physics.SphereCastAll(rb.position, 0.45f, step.normalized, step.magnitude, ~0, QueryTriggerInteraction.Collide);
        foreach (RaycastHit hit in hits)
        {
            if (hit.collider.TryGetComponent(out TeleportPortal portal))
            {
                portal.Teleport(rb);
                return;
            }
        }
    }

    public void ActivateBoost()
    {
        IsBoosting = true;
        boostTimer = acceleratorBoostDuration;
        CameraFollow.Shake(0.25f, 0.35f);

        rb.AddForce(
            Vector3.forward * acceleratorBoostForce,
            ForceMode.Impulse
        );
    }

    public void ResetBoost()
    {
        IsBoosting = false;
        boostTimer = 0f;
    }
}
