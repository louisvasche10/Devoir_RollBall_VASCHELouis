using UnityEngine;
public class TeleportPortal : MonoBehaviour
{
    [SerializeField] private Transform destination;
    [SerializeField] private AudioSource audioSource;

    private void OnTriggerEnter(Collider other)
    {
        if (!other.CompareTag("Player"))
        {
            return;
        }

        if (destination == null)
        {
            Debug.LogWarning("Aucune destination assignée au portail.");
            return;
        }

        Rigidbody rb = other.GetComponentInParent<Rigidbody>();

        if (rb == null)
        {
            Debug.LogWarning("Aucun Rigidbody trouvé sur le joueur.");
            return;
        }

        Teleport(rb);
    }

    // Aussi appelé par PlayerBoost : en boost, la boule va si vite qu'elle peut sauter par-dessus le trigger.
    public void Teleport(Rigidbody rb)
    {
        if (destination == null)
        {
            return;
        }

        PlaySoundTeleporter();
        BoulieFace.Dizzy();

        rb.position = destination.position;
        // Garde l'élan vers l'avant : la boule ressort de la poche sans s'arrêter net.
        rb.linearVelocity = new Vector3(0f, 0f, Mathf.Max(0f, rb.linearVelocity.z));
        rb.angularVelocity = Vector3.zero;
    }

    public void PlaySoundTeleporter()
    {
        if (audioSource != null)
        {
            audioSource.Play();
        }
    }
}
