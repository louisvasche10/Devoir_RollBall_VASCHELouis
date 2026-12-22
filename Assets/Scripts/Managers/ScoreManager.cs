using UnityEngine;

// Score de la partie en cours : distance parcourue (multipliée selon le palier de vitesse) + pièces ramassées.
// Le meilleur score est gardé entre les parties (PlayerPrefs).
public static class ScoreManager
{
    private const string BestScoreKey = "BestScore";

    // Points gagnés par pièce (1 mètre = 1 point).
    private const int CoinValue = 10;

    public static int Coins { get; private set; }
    public static float Distance { get; private set; }

    // Multiplicateur de score : monte d'un cran à chaque palier de vitesse.
    public static int Multiplier { get; set; } = 1;

    // Points de distance (chaque nouveau mètre vaut Multiplier points) et mètre le plus loin atteint.
    private static float distancePoints;
    private static float farthest;

    public static int Score
    {
        get { return Mathf.FloorToInt(distancePoints) + Coins * CoinValue; }
    }

    // Reculer puis revenir ne rapporte rien : seuls les mètres jamais faits comptent.
    public static void SetDistance(float distance)
    {
        Distance = distance;
        if (distance > farthest)
        {
            distancePoints += (distance - farthest) * Multiplier;
            farthest = distance;
        }
    }

    public static int BestScore
    {
        get { return PlayerPrefs.GetInt(BestScoreKey, 0); }
    }

    // Remet tout à zéro au lancement d'une partie.
    public static void ResetRun()
    {
        Coins = 0;
        Distance = 0f;
        distancePoints = 0f;
        farthest = 0f;
        Multiplier = 1;
    }

    // amount peut être négatif (malus), le total ne descend pas sous 0.
    public static void AddCoins(int amount)
    {
        Coins = Mathf.Max(0, Coins + amount);
    }

    // Enregistre le score s'il bat le record. Renvoie vrai si nouveau record.
    public static bool SaveBestScore()
    {
        if (Score <= BestScore)
        {
            return false;
        }

        PlayerPrefs.SetInt(BestScoreKey, Score);
        PlayerPrefs.Save();
        return true;
    }
}
