using UnityEngine;
using UnityEngine.Serialization;
using UnityEngine.UI;
using TMPro;

// Écran de fin de partie : score, record, distance et pièces,
// avec deux boutons (Rejouer / Menu) utilisables à la souris ou au clavier (Espace/Entrée, Échap).
public class GameOverHud : MonoBehaviour
{
    [Header("Écran de fin")]
    [FormerlySerializedAs("deathScreen")]
    [SerializeField] private GameObject gameOverScreen;
    [SerializeField] private GameObject gameHUD;

    [Header("Textes")]
    [FormerlySerializedAs("deathCountText")]
    [SerializeField] private TMP_Text scoreText;
    [SerializeField] private TMP_Text recordText;
    [SerializeField] private TMP_Text statsText;

    [Header("Boutons")]
    [SerializeField] private Button restartButton;
    [SerializeField] private Button menuButton;

    private bool isShowing;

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

        scoreText.text = ScoreManager.Score.ToString();
        recordText.text = GameManager.Instance.IsNewRecord
            ? "<color=#FFD54A>Nouveau record !</color>"
            : "Record : " + ScoreManager.BestScore;
        statsText.text = Mathf.FloorToInt(ScoreManager.Distance) + " m   •   "
            + "<color=#FFD54A>" + ScoreManager.Coins + " pièces</color>";

        gameOverScreen.SetActive(true);
    }
}
