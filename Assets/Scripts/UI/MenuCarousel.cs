using UnityEngine;
using UnityEngine.UI;

// Menu principal en carrousel : une seule page visible (Jouer, Boutique, Options, Quitter).
// Flèches gauche/droite (à l'écran ou au clavier) pour changer de page, Entrée/Espace pour valider.
public class MenuCarousel : MonoBehaviour
{
    [Header("Pages (un bouton par page, dans l'ordre)")]
    [SerializeField] private GameObject[] pages;

    [Header("Flèches")]
    [SerializeField] private Button previousButton;
    [SerializeField] private Button nextButton;

    [Tooltip("Panneaux qui cachent le carrousel quand ils sont ouverts (Options, Boutique).")]
    [SerializeField] private GameObject[] blockingPanels;

    [Header("Son (optionnel)")]
    [SerializeField] private AudioSource clickSound;

    private int current;

    private void Awake()
    {
        previousButton.onClick.AddListener(Previous);
        nextButton.onClick.AddListener(Next);
        Show(0);
    }

    private void Update()
    {
        bool panelOpen = IsPanelOpen();

        // Les flèches et le bouton courant disparaissent quand Options ou la Boutique sont ouvertes.
        previousButton.gameObject.SetActive(!panelOpen);
        nextButton.gameObject.SetActive(!panelOpen);
        pages[current].SetActive(!panelOpen);

        if (panelOpen)
        {
            return;
        }

        if (Input.GetKeyDown(KeyCode.LeftArrow) || Input.GetKeyDown(KeyCode.Q) || Input.GetKeyDown(KeyCode.A))
        {
            Previous();
        }
        else if (Input.GetKeyDown(KeyCode.RightArrow) || Input.GetKeyDown(KeyCode.D))
        {
            Next();
        }
        else if (Input.GetKeyDown(KeyCode.Return) || Input.GetKeyDown(KeyCode.Space))
        {
            pages[current].GetComponent<Button>().onClick.Invoke();
        }
    }

    public void Previous()
    {
        PlayClick();
        Show((current - 1 + pages.Length) % pages.Length);
    }

    public void Next()
    {
        PlayClick();
        Show((current + 1) % pages.Length);
    }

    private void Show(int index)
    {
        current = index;

        for (int i = 0; i < pages.Length; i++)
        {
            pages[i].SetActive(i == current);
        }
    }

    private bool IsPanelOpen()
    {
        foreach (GameObject panel in blockingPanels)
        {
            if (panel != null && panel.activeInHierarchy)
            {
                return true;
            }
        }

        return false;
    }

    private void PlayClick()
    {
        if (clickSound != null)
        {
            clickSound.Play();
        }
    }
}
