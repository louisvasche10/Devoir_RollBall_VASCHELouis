using UnityEngine;
using UnityEngine.Serialization;
using UnityEngine.UI;
using TMPro;

// Écran de fin de partie : score, record, distance et pièces,
// avec deux boutons (Rejouer / Menu) à cliquer à la souris.
public class GameOverHud : MonoBehaviour
{
    [Header("Écran de fin")]
    [FormerlySerializedAs("deathScreen")]
    [SerializeField] private GameObject gameOverScreen;
    [SerializeField] private GameObject gameHUD;

    [Header("Textes")]
    [Tooltip("Titre : remplacé par la phrase qui dit ce qui a tué Boulie.")]
    [SerializeField] private TMP_Text titleText;
    [FormerlySerializedAs("deathCountText")]
    [SerializeField] private TMP_Text scoreText;
    [SerializeField] private TMP_Text recordText;
    [SerializeField] private TMP_Text statsText;

    [Header("Boutons")]
    [SerializeField] private Button restartButton;
    [SerializeField] private Button menuButton;

    private void Awake()
    {
        gameOverScreen.SetActive(false);
        restartButton.onClick.AddListener(() => GameManager.Instance.Restart());
        menuButton.onClick.AddListener(() => GameManager.Instance.GoToMenu());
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

    private void Show()
    {
        Time.timeScale = 0f;

        if (gameHUD != null)
        {
            gameHUD.SetActive(false);
        }

        if (titleText != null)
        {
            string message = GameManager.Instance.DeathMessage;
            titleText.text = Lang.T(string.IsNullOrEmpty(message) ? "Partie terminée !" : message);
        }
        scoreText.text = ScoreManager.Score.ToString();
        recordText.text = GameManager.Instance.IsNewRecord
            ? "<color=#FFD54A>" + Lang.T("Nouveau record !", "New best!") + "</color>"
            : Lang.T("Record : ", "Best: ") + ScoreManager.BestScore;
        statsText.text = Mathf.FloorToInt(ScoreManager.Distance) + " m, "
            + "<color=#FFD54A>" + ScoreManager.Coins + Lang.T(" pièces", " coins") + "</color>";

        gameOverScreen.SetActive(true);
    }
}
