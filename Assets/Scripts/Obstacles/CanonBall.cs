using UnityEngine;

// Boulet tiré par un canon : part dans la direction donnée par le canon, puis disparaît.
public class CanonBall : MonoBehaviour
{
    [Header("Boulet")]
    [SerializeField] private float speed = 5f;
    [SerializeField] private float lifeTime = 5f;

    public void Launch(Vector3 direction)
    {
        GetComponent<Rigidbody>().linearVelocity = direction * speed;
        Destroy(gameObject, lifeTime);
    }
}
