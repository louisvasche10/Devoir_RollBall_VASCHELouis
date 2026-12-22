using UnityEngine;

// Pièce à ramasser : +1 pièce (voir PlayerCollect).
public class Coin : MonoBehaviour
{
    [SerializeField] private AudioSource audioSource;

    // pitch : la note monte quand on ramasse les pièces à la suite (voir PlayerCollect).
    public void PlaySound(float pitch = 1f)
    {
        if (audioSource != null)
        {
            audioSource.pitch = pitch;
            audioSource.Play();
        }
    }
}
