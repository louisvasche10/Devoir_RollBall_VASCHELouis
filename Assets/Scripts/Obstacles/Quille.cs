using UnityEngine;

// Quille renversable : mortelle en temps normal (DeathTriggerEffect), elle vole si Boulie la touche en boost.
// Elle se remet debout quand son segment est réaffiché (OnEnable).
[RequireComponent(typeof(Rigidbody))]
public class Quille : MonoBehaviour
{
    [SerializeField] private float knockForce = 9f;

    private Rigidbody body;
    private Collider hitbox;
    private Vector3 startPosition;
    private Quaternion startRotation;

    public bool IsDown { get; private set; }

    private void Awake()
    {
        body = GetComponent<Rigidbody>();
        hitbox = GetComponent<Collider>();
        startPosition = transform.localPosition;
        startRotation = transform.localRotation;
    }

    private void OnEnable()
    {
        IsDown = false;
        body.isKinematic = true;
        hitbox.isTrigger = true;
        transform.localPosition = startPosition;
        transform.localRotation = startRotation;
    }

    public void Knock(Vector3 playerVelocity)
    {
        if (IsDown)
        {
            return;
        }

        IsDown = true;
        Sfx.Play(Sfx.Son.Quille, Mathf.InverseLerp(5f, 60f, playerVelocity.magnitude) * 0.7f + 0.3f);
        // Collider solide : la quille rebondit sur le tapis et ne tue plus.
        hitbox.isTrigger = false;
        body.isKinematic = false;
        Vector3 push = playerVelocity.normalized + Vector3.up * 0.8f + Random.insideUnitSphere * 0.4f;
        body.AddForce(push * knockForce, ForceMode.Impulse);
        body.AddTorque(Random.insideUnitSphere * knockForce, ForceMode.Impulse);
        GetComponentInParent<QuillesGroup>()?.OnPinDown(this, playerVelocity);
    }
}
