using UnityEngine;

// Pièce à ramasser : +1 pièce (voir PlayerCollect).
public class Coin : MonoBehaviour
{
    [SerializeField] private AudioSource audioSource;

    public void PlaySound()
    {
        if (audioSource != null)
        {
            audioSource.Play();
        }
    }
}
