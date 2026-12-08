using UnityEngine;

// Boulet tiré par un canon : part sur le côté (axe X) puis disparaît.
public class CanonBall : MonoBehaviour
{
    [Header("Boulet")]
    [SerializeField] private float speed = 5f;
    [Tooltip("-1 = vers la gauche, 1 = vers la droite.")]
    [SerializeField] private float directionX = -1f;
    [SerializeField] private float lifeTime = 5f;

    // Canon d'un segment en miroir : le boulet part de l'autre côté.
    public void FlipDirection()
    {
        directionX = -directionX;
    }

    private void Start()
    {
        GetComponent<Rigidbody>().linearVelocity = new Vector3(directionX * speed, 0f, 0f);
        Destroy(gameObject, lifeTime);
    }
}
