using UnityEngine;

// Joue le son de clic des boutons du menu (appelé par l'événement OnClick).
public class ButtonSound : MonoBehaviour
{
    [SerializeField] private AudioSource clickSound;

    public void PlayClickSound()
    {
        clickSound.Play();
    }
}