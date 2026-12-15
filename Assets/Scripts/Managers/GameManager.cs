using System;
using UnityEngine;
using UnityEngine.SceneManagement;

// Chef d'orchestre de la partie infinie :
// suit la distance parcourue, accélère le jeu avec le temps et gère la fin de partie.
// Un seul GameManager par scène (prefab DeadSystem).
public class GameManager : MonoBehaviour
{
    public static GameManager Instance { get; private set; }

    [Header("Chute")]
    [Tooltip("Mètres sous la hauteur de départ à partir desquels le joueur est tombé : fin de partie immédiate.")]
    [SerializeField] private float fallDepth = 3f;

    [Header("Accélération")]
    [Tooltip("Vitesse du jeu atteinte au bout de 'secondsToMaxSpeed' (1 = vitesse normale).")]
    [SerializeField] private float maxGameSpeed = 1.6f;
    [SerializeField] private float secondsToMaxSpeed = 180f;

    [Header("Scènes")]
    [SerializeField] private string mainMenuScene = "MainMenu";

    public bool IsGameOver { get; private set; }
    public bool IsNewRecord { get; private set; }

    // Prévient le HUD de fin de partie.
    public event Action OnGameOver;

    private Transform player;
    private float startZ;
    private float startY;
    private float runTime;

    private void Awake()
    {
        Instance = this;
        Time.timeScale = 1f;
        ScoreManager.ResetRun();
        PlayerJump.ResetJumps();

        player = FindFirstObjectByType<PlayerMovement>().transform;
        startZ = player.position.z;
        startY = player.position.y;
    }

    private void Update()
    {
        if (IsGameOver)
        {
            return;
        }

        // Arrêt du tuto : tout est figé, et l'accélération ne compte pas ce temps-là.
        if (TutoPath.Paused)
        {
            Time.timeScale = 0f;
            return;
        }

        // Tout le jeu accélère doucement (déplacements, obstacles, canons) sans toucher aux réglages du joueur.
        runTime += Time.unscaledDeltaTime;
        Time.timeScale = Mathf.Lerp(1f, maxGameSpeed, runTime / secondsToMaxSpeed);

        ScoreManager.Distance = player.position.z - startZ;

        // La piste est à plat : passer sous le départ veut dire qu'on est tombé.
        if (player.position.y < startY - fallDepth)
        {
            GameOver("Boulie a raté la table…");
        }
    }

    // Phrase affichée sur l'écran de fin, selon ce qui a tué Boulie.
    public string DeathMessage { get; private set; }

    // Appelé par les obstacles (DeathTriggerEffect) ou en cas de chute.
    public void GameOver(string message = null)
    {
        if (IsGameOver)
        {
            return;
        }

        IsGameOver = true;
        DeathMessage = message;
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
