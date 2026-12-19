using UnityEngine;
using UnityEngine.UI;

// Chemin du tuto (tant qu'il n'est pas fini) : quand Boulie arrive près d'un arrêt, le jeu se fige
// et l'illustration de l'élément s'affiche avec le bouton Continuer.
// Tout est déjà posé dans la scène : le segment Tuto, ses arrêts et le panneau.
public class TutoPath : MonoBehaviour
{
    public const string DoneKey = "TutoFait";

    [SerializeField] private GameObject panel;
    [SerializeField] private Image illustration;
    [SerializeField] private Button continueButton;
    [Tooltip("Arrêts du chemin, dans l'ordre, avec l'illustration du même numéro.")]
    [SerializeField] private Transform[] stops;
    [SerializeField] private Sprite[] images;
    [Tooltip("Distance (m) avant l'arrêt où le jeu se fige.")]
    [SerializeField] private float triggerDistance = 8f;
    [Tooltip("Bout du chemin du tuto : le tuto n'est fini qu'une fois la dernière zone d'entraînement passée.")]
    [SerializeField] private Transform finish;

    public static bool Pending => PlayerPrefs.GetInt(DoneKey, 0) == 0;
    public static bool Paused { get; private set; }

    private Transform player;
    private bool active;
    private int next;

    private void Awake()
    {
        Paused = false;
        active = Pending;
        panel.SetActive(false);
        player = FindFirstObjectByType<PlayerMovement>().transform;
        continueButton.onClick.AddListener(Continue);
    }

    private void Update()
    {
        if (!active || Paused || GameManager.Instance.IsGameOver)
        {
            return;
        }

        // Le tuto n'est fini qu'au bout du chemin : si Boulie meurt avant, il revient à la partie suivante.
        if (next >= stops.Length)
        {
            if (player.position.z > finish.position.z)
            {
                active = false;
                PlayerPrefs.SetInt(DoneKey, 1);
                PlayerPrefs.Save();
            }
            return;
        }

        if (player.position.z > stops[next].position.z - triggerDistance)
        {
            Paused = true;
            illustration.sprite = images[next];
            panel.SetActive(true);
        }
    }

    private void Continue()
    {
        panel.SetActive(false);
        Paused = false;
        next++;
    }
}
