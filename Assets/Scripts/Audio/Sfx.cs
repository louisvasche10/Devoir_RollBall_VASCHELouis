using UnityEngine;

// Bruitages du jeu, joués par une seule AudioSource (sur la caméra) : Sfx.Play(Sfx.Son.Saut).
// PlayOneShot : plusieurs bruits peuvent se superposer, et ils jouent même quand le jeu est figé.
public class Sfx : MonoBehaviour
{
    public enum Son { Mort, Saut, Atterrissage, Quille, Bande, Triangle, Canon, Strike }

    [SerializeField] private AudioSource source;
    [SerializeField] private AudioClip mort, saut, atterrissage, quille, bande, triangle, canon, strike;

    private static Sfx instance;

    private void Awake()
    {
        instance = this;
    }

    // volume de 0 à 1 : la force du choc.
    public static void Play(Son son, float volume = 1f)
    {
        if (instance != null && volume > 0.02f)
        {
            instance.source.PlayOneShot(instance.Clip(son), Mathf.Min(volume, 1f));
        }
    }

    // Plus le bruit est loin de la caméra, plus il est faible (rien au-delà de range mètres).
    public static void PlayNear(Son son, Vector3 position, float range = 45f)
    {
        if (instance != null)
        {
            Play(son, 1f - Vector3.Distance(position, instance.transform.position) / range);
        }
    }

    private AudioClip Clip(Son son) => son switch
    {
        Son.Mort => mort,
        Son.Saut => saut,
        Son.Atterrissage => atterrissage,
        Son.Quille => quille,
        Son.Bande => bande,
        Son.Triangle => triangle,
        Son.Canon => canon,
        _ => strike,
    };
}
