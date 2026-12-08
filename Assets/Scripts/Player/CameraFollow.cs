using UnityEngine;

// Suit la boule en gardant l'écart de départ entre la caméra et la cible.
// La hauteur est lissée : sauts, chutes d'étage et poches ne font plus sauter l'image.
public class CameraFollow : MonoBehaviour
{
    [SerializeField] private Transform target;
    [Tooltip("Temps (s) pour rattraper un changement de hauteur.")]
    [SerializeField] private float heightSmoothTime = 0.15f;

    private Vector3 offset;
    private float heightVelocity;

    private void Start()
    {
        offset = transform.position - target.position;
    }

    // LateUpdate : après le déplacement du joueur, pour éviter les saccades.
    private void LateUpdate()
    {
        Vector3 position = target.position + offset;
        position.y = Mathf.SmoothDamp(transform.position.y, position.y, ref heightVelocity, heightSmoothTime);
        transform.position = position;
    }
}
