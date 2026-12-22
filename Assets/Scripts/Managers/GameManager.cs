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

    [Header("Accélération (plus on survit, plus tout va vite)")]
    [Tooltip("Vitesse du jeu vers laquelle on tend sur une très longue course (1 = vitesse normale).")]
    [SerializeField] private float topSpeed = 2.5f;
    [Tooltip("Mètres pour faire 63 % du chemin vers topSpeed : ça monte vite au début puis ça plafonne.")]
    [SerializeField] private float speedDistance = 1500f;
    [Tooltip("Tous les combien de mètres un palier est annoncé et le multiplicateur de score monte.")]
    [SerializeField] private float stepDistance = 500f;
    [SerializeField] private int maxMultiplier = 10;

    [Header("Scènes")]
    [SerializeField] private string mainMenuScene = "MainMenu";

    public bool IsGameOver { get; private set; }
    public bool IsNewRecord { get; private set; }

    // Prévient le HUD de fin de partie.
    public event Action OnGameOver;

    private Transform player;
    private float startZ;
    private float startY;
    // Début de la course qui compte pour l'accélération (après le tuto).
    private float runStartZ;

    private void Awake()
    {
        Instance = this;
        Time.timeScale = 1f;
        ScoreManager.ResetRun();
        PlayerJump.ResetJumps();

        player = FindFirstObjectByType<PlayerMovement>().transform;
        startZ = player.position.z;
        startY = player.position.y;
        runStartZ = startZ;
    }

    private void OnDestroy()
    {
        Cursor.visible = true;
    }

    private void Update()
    {
        if (IsGameOver)
        {
            return;
        }

        // Pas de curseur pendant la course : il revient pour les cartes du tuto, la fin de partie et le menu.
        Cursor.visible = TutoPath.Paused;

        // Arrêt du tuto : tout est figé, et l'accélération ne compte pas ce temps-là.
        if (TutoPath.Paused)
        {
            Time.timeScale = 0f;
            return;
        }

        // Pendant le tuto, la vitesse reste normale : la course commence à sa sortie.
        if (TutoPath.Pending)
        {
            runStartZ = player.position.z;
        }

        // Tout le jeu accélère (déplacements, obstacles, canons) : les sauts gardent la même trajectoire.
        float run = Mathf.Max(0f, player.position.z - runStartZ);
        Time.timeScale = 1f + (topSpeed - 1f) * (1f - Mathf.Exp(-run / speedDistance));

        // Palier : annonce et multiplicateur de score en plus.
        int multiplier = Mathf.Min(1 + Mathf.FloorToInt(run / stepDistance), maxMultiplier);
        if (multiplier > ScoreManager.Multiplier)
        {
            ScoreManager.Multiplier = multiplier;
            Announcer.Show(Lang.T("Plus vite !", "Faster!") + "\n<size=60%>Score x" + multiplier + "</size>", new Color(1f, 0.84f, 0.29f));
            MusicPlaylist.SpeedUp(1f + 0.02f * (multiplier - 1));
            CameraFollow.Shake(0.15f, 0.4f);
        }

        ScoreManager.SetDistance(player.position.z - startZ);

        // La piste est à plat : passer sous le départ veut dire qu'on est tombé.
        if (player.position.y < startY - fallDepth)
        {
            GameOver("Boulie part flotter dans l'espace !");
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
        Cursor.visible = true;
        DeathMessage = message;
        Sfx.Play(Sfx.Son.Mort);
        CameraFollow.Shake(0.5f, 0.5f);
        IsNewRecord = ScoreManager.SaveBestScore();

        // Les pièces de la partie vont dans la cagnotte de la boutique.
        SkinWallet.AddCoins(ScoreManager.Coins);
        OnGameOver?.Invoke();
    }

    public void Restart()
    {
        LoadScene(SceneManager.GetActiveScene().name);
    }

    public void GoToMenu()
    {
        LoadScene(mainMenuScene);
    }

    // Le jeu reste figé pendant que la musique baisse.
    private void LoadScene(string scene)
    {
        MusicPlaylist.FadeOut(() =>
        {
            Time.timeScale = 1f;
            SceneManager.LoadScene(scene);
        });
    }
}
