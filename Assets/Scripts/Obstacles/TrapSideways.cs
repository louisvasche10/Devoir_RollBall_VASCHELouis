using UnityEngine;

// Piège qui fait des allers-retours de gauche à droite autour de sa position de départ.
// Travaille en position locale pour suivre le segment quand il est déplacé.
public class TrapSideways : MonoBehaviour
{
    [Tooltip("Distance parcourue de chaque côté.")]
    [SerializeField] private float distance = 3f;
    [SerializeField] private float speed = 2f;

    private Vector3 startLocalPosition;

    private void Awake()
    {
        startLocalPosition = transform.localPosition;
    }

    private void Update()
    {
        float offset = Mathf.PingPong(Time.time * speed, distance * 2f) - distance;
        transform.localPosition = startLocalPosition + Vector3.right * offset;
    }
}
