using UnityEngine;

// Malus : fait perdre une pièce quand on le touche (voir PlayerCollect).
public class Malus : MonoBehaviour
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
