using UnityEngine;

// Piège qui fonce vers le joueur quand il s'approche (une grosse boule de billard qui roule vers lui).
// Reprend sa place de départ à chaque réactivation, car les segments sont réutilisés.
public class TrapForward : MonoBehaviour
{
    [SerializeField] private float rollSpeed = 14f;
    [Tooltip("Distance (en Z) à laquelle le piège se met à bouger. Boulie roule à 15 m/s : 45 m laisse ~1,5 s pour réagir.")]
    [SerializeField] private float triggerDistance = 45f;

    [Header("Boule qui roule (optionnel)")]
    [Tooltip("Modèle tourné pendant le déplacement, pour qu'il roule au lieu de glisser.")]
    [SerializeField] private Transform rollingModel;
    [SerializeField] private float rollRadius = 1.75f;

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
        if (!isMoving && transform.position.z - player.position.z <= triggerDistance)
        {
            isMoving = true;
        }

        if (isMoving)
        {
            transform.position += Vector3.back * rollSpeed * Time.deltaTime;

            if (rollingModel != null)
            {
                // Distance parcourue / rayon = angle de rotation (vers l'arrière, autour de l'axe X).
                rollingModel.Rotate(-rollSpeed * Time.deltaTime / rollRadius * Mathf.Rad2Deg, 0f, 0f, Space.World);
            }
        }
    }
}
