using UnityEngine;

// Score de la partie en cours : distance parcourue + pièces ramassées.
// Le meilleur score est gardé entre les parties (PlayerPrefs).
public static class ScoreManager
{
    private const string BestScoreKey = "BestScore";

    // Points gagnés par pièce (1 mètre = 1 point).
    private const int CoinValue = 10;

    public static int Coins { get; private set; }
    public static float Distance { get; set; }

    public static int Score
    {
        get { return Mathf.FloorToInt(Distance) + Coins * CoinValue; }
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
