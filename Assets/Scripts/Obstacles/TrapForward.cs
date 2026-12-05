using UnityEngine;

// Piège qui fonce vers le joueur quand il s'approche (comme un train qui arrive en face).
// Reprend sa place de départ à chaque réactivation, car les segments sont réutilisés.
public class TrapForward : MonoBehaviour
{
    [SerializeField] private float speed = 5f;
    [Tooltip("Distance (en Z) à laquelle le piège se met à bouger.")]
    [SerializeField] private float detectionDistance = 15f;

    private Transform player;
    private Vector3 startLocalPosition;
    private bool isMoving;

    private void Awake()
    {
        player = FindFirstObjectByType<PlayerMovement>().transform;
        startLocalPosition = transform.localPosition;
    }

    private void OnEnable()
    {
        transform.localPosition = startLocalPosition;
        isMoving = false;
    }

    private void Update()
    {
        if (!isMoving && transform.position.z - player.position.z <= detectionDistance)
        {
            isMoving = true;
        }

        if (isMoving)
        {
            transform.position += Vector3.back * speed * Time.deltaTime;
        }
    }
}
