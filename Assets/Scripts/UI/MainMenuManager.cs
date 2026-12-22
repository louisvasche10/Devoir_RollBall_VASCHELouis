using UnityEngine;
using UnityEngine.SceneManagement;

// Boutons du menu principal (reliés dans l'inspecteur des boutons).
public class MainMenuManager : MonoBehaviour
{
    [Header("Panels")]
    [SerializeField] private GameObject optionsPanel;

    [Header("Scène de jeu")]
    [SerializeField] private string gameScene = "Endless";

    public void PlayGame()
    {
        MusicPlaylist.FadeOut(() => SceneManager.LoadScene(gameScene));
    }

    public void Options()
    {
        optionsPanel.SetActive(true);
    }

    public void CloseOptions()
    {
        optionsPanel.SetActive(false);
    }

    public void QuitGame()
    {
        Application.Quit();
    }
}
