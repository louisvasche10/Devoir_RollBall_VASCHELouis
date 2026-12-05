using UnityEngine;
using UnityEngine.Serialization;
using TMPro;

// Écran de fin de partie : affiche le score et le record,
// puis Espace/Entrée pour rejouer ou Échap pour revenir au menu.
public class GameOverHud : MonoBehaviour
{
    [Header("Écran de fin")]
    [FormerlySerializedAs("deathScreen")]
    [SerializeField] private GameObject gameOverScreen;
    [FormerlySerializedAs("deathCountText")]
    [SerializeField] private TMP_Text scoreText;
    [SerializeField] private GameObject gameHUD;

    private bool isShowing;

    private void Awake()
    {
        gameOverScreen.SetActive(false);
    }

    private void Start()
    {
        GameManager.Instance.OnGameOver += Show;
    }

    private void OnDestroy()
    {
        if (GameManager.Instance != null)
        {
            GameManager.Instance.OnGameOver -= Show;
        }
    }

    private void Update()
    {
        if (!isShowing)
        {
            return;
        }

        if (Input.GetKeyDown(KeyCode.Space) || Input.GetKeyDown(KeyCode.Return))
        {
            GameManager.Instance.Restart();
        }
        else if (Input.GetKeyDown(KeyCode.Escape))
        {
            GameManager.Instance.GoToMenu();
        }
    }

    private void Show()
    {
        isShowing = true;
        Time.timeScale = 0f;

        if (gameHUD != null)
        {
            gameHUD.SetActive(false);
        }

        string record = GameManager.Instance.IsNewRecord
            ? "<color=#FFD54A>Nouveau record !</color>"
            : "Record : " + ScoreManager.BestScore;

        // Un seul texte, mis en forme avec des balises TextMeshPro (tailles et couleurs).
        scoreText.text = "<size=50%>SCORE</size>\n"
            + ScoreManager.Score + "\n"
            + "<size=50%>" + record + "</size>\n"
            + "<size=40%><color=#CFCFCF>" + Mathf.FloorToInt(ScoreManager.Distance) + " m   |   "
            + ScoreManager.Coins + " pièces</color></size>\n\n"
            + "<size=35%>Espace : rejouer   |   Échap : menu</size>";

        gameOverScreen.SetActive(true);
    }
}
