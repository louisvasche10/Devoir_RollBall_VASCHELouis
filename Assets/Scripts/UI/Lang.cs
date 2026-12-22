using System;
using System.Collections.Generic;
using System.Text.RegularExpressions;
using UnityEngine;

// Langue du jeu (anglais par défaut, français au choix dans Options).
// Les textes posés dans les scènes et prefabs restent en français : on les traduit à l'affichage.
public static class Lang
{
    private const string PrefKey = "Language";

    public static event Action Changed;

    public static bool English => PlayerPrefs.GetString(PrefKey, "en") == "en";

    public static void Toggle()
    {
        PlayerPrefs.SetString(PrefKey, English ? "fr" : "en");
        PlayerPrefs.Save();
        Changed?.Invoke();
    }

    // Texte écrit dans le code : on donne les deux versions.
    public static string T(string fr, string en)
    {
        return English ? en : fr;
    }

    // Texte venu d'une scène ou d'un prefab (en français) : traduit s'il est connu.
    public static string T(string fr)
    {
        if (!English || string.IsNullOrEmpty(fr))
        {
            return fr;
        }
        return English_.TryGetValue(fr, out string en) ? en : fr;
    }

    // Nom de skin de la boutique : « Boule 3  <size=55%><color=…>COMMUN</color></size> ».
    public static string SkinName(string fr)
    {
        if (!English || string.IsNullOrEmpty(fr))
        {
            return fr;
        }
        int cut = fr.IndexOf("  <", StringComparison.Ordinal);
        string name = cut < 0 ? fr : fr.Substring(0, cut);
        string rest = cut < 0 ? "" : fr.Substring(cut);
        name = Regex.Replace(T(name), @"^Boule (\d+)$", "Ball $1");
        rest = rest.Replace("COMMUN", "COMMON").Replace("ÉPIQUE", "EPIC").Replace("LÉGENDAIRE", "LEGENDARY");
        return name + rest;
    }

    private static readonly Dictionary<string, string> English_ = new Dictionary<string, string>
    {
        // Menus
        { "JOUER", "PLAY" },
        { "QUITTER", "QUIT" },
        { "RETOUR", "BACK" },
        { "Revoir la table d'école", "Back to school" },
        { "CONTINUER", "CONTINUE" },
        { "Partie terminée !", "Game over!" },
        { "REJOUER", "PLAY AGAIN" },
        { "BOUTIQUE", "SHOP" },
        { "ACHETER", "BUY" },
        { "ESPACE", "SPACE" },
        { "Espace", "Space" },
        { "Échap", "Esc" },

        // Messages de mort
        { "Boulie a perdu !", "Boulie lost!" },
        { "Boulie a mangé un boulet !", "Boulie bit the cannonball!" },
        { "Boulie s'est fait ratatiner !", "Boulie got bowled over!" },
        { "Coup de queue en pleine face !", "Cue to the face!" },
        { "Vers l'infini et au-delà !", "To infinity and beyond!" },
        { "RIP Boulie !", "RIP Boulie!" },
        { "Boulie s'est fait aplatir !", "Boulie got racked!" },
        { "Boulie part flotter dans l'espace !", "Boulie is lost in space!" },

        // Skins
        { "Pastèque", "Watermelon" },
        { "Balle de tennis", "Tennis ball" },
        { "Basket", "Basketball" },
        { "Boule de neige", "Snowball" },
        { "Coccinelle", "Ladybug" },
        { "Œil", "Eyeball" },
        { "Planète", "Planet" },
        { "Boule disco", "Disco ball" },
        { "Lave", "Lava" },
        { "Or massif", "Solid gold" },
        { "8 cosmique", "Cosmic 8" },
    };
}
