using System;
using UnityEngine;
using UnityEngine.SceneManagement;

// Chef d'orchestre de la partie infinie :
// suit la distance parcourue et gère la fin de partie.
// Un seul GameManager par scène (prefab DeadSystem).
public class GameManager : MonoBehaviour
{
    public static GameManager Instance { get; private set; }

    [Header("Chute")]
    [Tooltip("Sous cette hauteur, le joueur est tombé de la piste : fin de partie.")]
    [SerializeField] private float fallLimitY = -10f;

    [Header("Scènes")]
    [SerializeField] private string mainMenuScene = "MainMenu";

    public bool IsGameOver { get; private set; }
    public bool IsNewRecord { get; private set; }

    // Prévient le HUD de fin de partie.
    public event Action OnGameOver;

    private Transform player;
    private float startZ;

    private void Awake()
    {
        Instance = this;
        Time.timeScale = 1f;
        ScoreManager.ResetRun();
        PlayerJump.ResetJumps();

        player = FindFirstObjectByType<PlayerMovement>().transform;
        startZ = player.position.z;
    }

    private void Update()
    {
        if (IsGameOver)
        {
            return;
        }

        ScoreManager.Distance = player.position.z - startZ;

        if (player.position.y < fallLimitY)
        {
            GameOver();
        }
    }

    // Appelé par les obstacles (DeathTriggerEffect) ou en cas de chute.
    public void GameOver()
    {
        if (IsGameOver)
        {
            return;
        }

        IsGameOver = true;
        IsNewRecord = ScoreManager.SaveBestScore();

        // Les pièces de la partie vont dans la cagnotte de la boutique.
        SkinWallet.AddCoins(ScoreManager.Coins);
        OnGameOver?.Invoke();
    }

    public void Restart()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }

    public void GoToMenu()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(mainMenuScene);
    }
}
