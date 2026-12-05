using UnityEngine;
public class AcceleratorEffect : MonoBehaviour
{
    [SerializeField] private AudioSource audioSource;

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            PlayerBoost playerBoost = other.GetComponent<PlayerBoost>();

            if (playerBoost != null)
            {
                PlaySoundAccelerator();
                playerBoost.ActivateBoost();
                // Caché plutôt que détruit : le segment le réaffiche quand il est recyclé.
                gameObject.SetActive(false);
            }
        }
    }

    public void PlaySoundAccelerator()
    {
        if (audioSource != null)
        {
            audioSource.Play();
        }
    }
}