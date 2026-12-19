using UnityEngine;

public class PlayerMovement : MonoBehaviour
{
    [Header("Déplacement gauche/droite")]
    [SerializeField] private float horizontalSpeed = 6f;
    [SerializeField] private float horizontalLerpSpeed = 4f;

    [Header("Vitesse vers l'avant")]
    [SerializeField] private float normalSpeed = 15f;
    [SerializeField] private float brakeSpeed = 2f;
    [SerializeField] private float forwardAcceleration = 25f;

    [Header("Anti-blocage")]
    [Tooltip("Sous cette vitesse vers l'avant, sans freiner, pendant 'stuckTime' secondes : Boulie est coincée.")]
    [SerializeField] private float stuckSpeed = 2f;
    [SerializeField] private float stuckTime = 0.4f;
    [Tooltip("Durée max (s) du dégagement : Boulie recule et glisse vers le côté libre jusqu'à voir la voie dégagée.")]
    [SerializeField] private float unstuckTime = 1.5f;
    [SerializeField] private float unstuckBackSpeed = 3f;

    private Rigidbody rb;
    private PlayerInput playerInput;
    private PlayerBoost playerBoost;

    private float wallControlTimer;
    private float slowTimer;
    private float unstuckTimer;
    private float unstuckSide;

    private void Awake()
    {
        rb = GetComponent<Rigidbody>();
        playerInput = GetComponent<PlayerInput>();
        playerBoost = GetComponent<PlayerBoost>();
    }

    private void FixedUpdate()
    {
        Vector3 velocity = rb.linearVelocity;

        // Coincée contre une bande (fourche, coin en V, bout de pente) : elle recule en glissant vers le côté libre
        // jusqu'à voir la voie dégagée devant elle (avancer la ramènerait au fond du coin).
        if (unstuckTimer > 0f && (unstuckTimer > unstuckTime - 0.2f || BlockedAhead()))
        {
            unstuckTimer -= Time.fixedDeltaTime;
            velocity.x = unstuckSide * horizontalSpeed;
            velocity.z = -unstuckBackSpeed;
            rb.linearVelocity = velocity;
            return;
        }
        unstuckTimer = 0f;
        slowTimer = !playerInput.BrakeInput && velocity.z < stuckSpeed ? slowTimer + Time.fixedDeltaTime : 0f;
        if (slowTimer > stuckTime)
        {
            slowTimer = 0f;
            unstuckTimer = unstuckTime;
            unstuckSide = FreeSide();
        }

        // Déplacement latéral progressif
        if (wallControlTimer > 0f)
        {
            wallControlTimer -= Time.fixedDeltaTime;

            velocity.x = Mathf.Lerp(velocity.x,0f,horizontalLerpSpeed * Time.fixedDeltaTime);
        }
        else
        {
            float targetHorizontalSpeed =
                playerInput.HorizontalInput * horizontalSpeed;

            velocity.x = Mathf.Lerp(
                velocity.x,targetHorizontalSpeed,horizontalLerpSpeed * Time.fixedDeltaTime);
        }

        // Vitesse sur z
        float currentSpeed = normalSpeed;

        if (playerInput.BrakeInput)
        {
            currentSpeed = brakeSpeed;
        }

        // Accélération progressive 
        velocity.z = Mathf.MoveTowards(velocity.z,currentSpeed,forwardAcceleration * Time.fixedDeltaTime);

        rb.linearVelocity = velocity;
    }

    private bool BlockedAhead()
    {
        return Physics.SphereCast(rb.position, 0.45f, Vector3.forward, out _, 2.5f, ~0, QueryTriggerInteraction.Ignore);
    }

    // Côté (-1 gauche, 1 droite) le plus dégagé, sans envoyer Boulie dans le vide.
    private float FreeSide()
    {
        return Room(Vector3.right) >= Room(Vector3.left) ? 1f : -1f;
    }

    private float Room(Vector3 side)
    {
        if (!Physics.Raycast(rb.position + side * 2f, Vector3.down, 3f, ~0, QueryTriggerInteraction.Ignore))
        {
            return 0f;
        }
        return Physics.Raycast(rb.position, side, out RaycastHit hit, 20f, ~0, QueryTriggerInteraction.Ignore) ? hit.distance : 20f;
    }

    public void BlockHorizontalControl(float duration)
    {
        wallControlTimer = duration;
    }

    public void ResetPlayer(Vector3 respawnPosition)
    {
        transform.position = respawnPosition;

        rb.linearVelocity = Vector3.zero;
        rb.angularVelocity = Vector3.zero;

        wallControlTimer = 0f;
        slowTimer = 0f;
        unstuckTimer = 0f;
        playerBoost.ResetBoost();
    }
}
