using UnityEngine;

// Queue suspendue au portique : elle se balance d'une bande à l'autre comme une balançoire.
// À mettre sur l'axe (le pivot) ; la queue et ses colliders sont ses enfants ou sur le même objet.
// Le temps du jeu accélère avec la course, la balançoire aussi.
public class QueueBalancoire : MonoBehaviour
{
    [Tooltip("Angle max de chaque côté (degrés).")]
    [SerializeField] private float amplitude = 40f;
    [Tooltip("Durée d'un aller-retour complet (s).")]
    [SerializeField] private float period = 2.6f;
    [Tooltip("Décalage dans le cycle (0 à 1), pour que deux queues voisines ne soient pas en même temps au milieu.")]
    [Range(0f, 1f)] [SerializeField] private float phase;

    private void Update()
    {
        float angle = amplitude * Mathf.Sin((Time.time / period + phase) * 2f * Mathf.PI);
        transform.localRotation = Quaternion.Euler(0f, 0f, angle);
    }
}
