using UnityEngine;

public class PlayerJump : MonoBehaviour
{
    [Header("Jump Settings")]
    [SerializeField] private float jumpForce = 10f;
    [SerializeField] private float groundCheckDistance = 0.8f;

    [Header("Feedback")]
    [Tooltip("Onde de choc au sol (particules en cercle) au saut et à l'atterrissage.")]
    [SerializeField] private ParticleSystem onde;
    [Tooltip("Vitesse de chute (m/s) à partir de laquelle l'atterrissage fait du bruit.")]
    [SerializeField] private float landingSpeed = 4f;

    public static int JumpCount = 0;

    private Rigidbody rb;
    private bool wasGrounded = true;
    private float fallSpeed;

    private void Start()
    {
        rb = GetComponent<Rigidbody>();
    }

    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.Space) && JumpCount > 0 && IsGrounded())
        {
            Jump();
        }
    }

    // Atterrissage : la vitesse de chute du pas précédent donne la force du choc.
    private void FixedUpdate()
    {
        bool grounded = IsGrounded();
        if (grounded && !wasGrounded && fallSpeed > landingSpeed)
        {
            float force = Mathf.InverseLerp(landingSpeed, 20f, fallSpeed);
            Sfx.Play(Sfx.Son.Atterrissage, 0.3f + 0.7f * force);
            Burst(Mathf.RoundToInt(20 + 30 * force));
            CameraFollow.Shake(0.2f * force, 0.25f);
        }
        wasGrounded = grounded;
        fallSpeed = -rb.linearVelocity.y;
    }

    private bool IsGrounded()
    {
        return Physics.Raycast(transform.position, Vector3.down, groundCheckDistance);
    }

    private void Jump()
    {
        Vector3 velocity = rb.linearVelocity;
        velocity.y = jumpForce;
        rb.linearVelocity = velocity;

        JumpCount = JumpCount - 1;
        Sfx.Play(Sfx.Son.Saut);
        Burst(30);
    }

    // L'onde part du sol sous Boulie, à plat même si la boule tourne.
    private void Burst(int count)
    {
        if (onde != null)
        {
            onde.transform.SetPositionAndRotation(transform.position + Vector3.down * 0.45f, Quaternion.identity);
            onde.Emit(count);
        }
    }

    public static void AddJump()
    {
        JumpCount = JumpCount + 1;
    }
    public static void ResetJumps()
    {
        JumpCount = 0;
    }

}