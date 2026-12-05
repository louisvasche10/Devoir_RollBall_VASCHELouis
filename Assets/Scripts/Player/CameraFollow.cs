using UnityEngine;

// Suit la boule en gardant l'écart de départ entre la caméra et la cible.
public class CameraFollow : MonoBehaviour
{
    [SerializeField] private Transform target;

    private Vector3 offset;

    private void Start()
    {
        offset = transform.position - target.position;
    }

    // LateUpdate : après le déplacement du joueur, pour éviter les saccades.
    private void LateUpdate()
    {
        transform.position = target.position + offset;
    }
}
