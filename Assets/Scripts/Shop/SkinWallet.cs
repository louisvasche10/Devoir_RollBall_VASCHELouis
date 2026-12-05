using UnityEngine;

// Cagnotte de pièces et skins achetés, sauvegardés entre les parties (PlayerPrefs).
// Un skin est identifié par le nom de son modèle dans Assets/Resources/Skins ("" = Boulie de base).
public static class SkinWallet
{
    private const string CoinsKey = "WalletCoins";
    private const string SelectedKey = "SelectedSkin";
    private const string OwnedPrefix = "SkinOwned_";

    public static int Coins
    {
        get { return PlayerPrefs.GetInt(CoinsKey, 0); }
        private set { PlayerPrefs.SetInt(CoinsKey, value); PlayerPrefs.Save(); }
    }

    public static string SelectedSkin
    {
        get { return PlayerPrefs.GetString(SelectedKey, ""); }
        set { PlayerPrefs.SetString(SelectedKey, value); PlayerPrefs.Save(); }
    }

    // Ajoute les pièces gagnées pendant une partie.
    public static void AddCoins(int amount)
    {
        Coins = Mathf.Max(0, Coins + amount);
    }

    public static bool IsOwned(string skinId)
    {
        return string.IsNullOrEmpty(skinId) || PlayerPrefs.GetInt(OwnedPrefix + skinId, 0) == 1;
    }

    // Achète le skin si on a assez de pièces. Renvoie faux sinon.
    public static bool TryBuy(string skinId, int price)
    {
        if (IsOwned(skinId))
        {
            return true;
        }

        if (Coins < price)
        {
            return false;
        }

        Coins -= price;
        PlayerPrefs.SetInt(OwnedPrefix + skinId, 1);
        PlayerPrefs.Save();
        return true;
    }
}
