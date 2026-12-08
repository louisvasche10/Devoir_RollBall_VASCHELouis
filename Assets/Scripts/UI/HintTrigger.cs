using System.Collections.Generic;
using UnityEngine;

// Marque à la craie posée sur le tapis devant un objet (poche, boule blanche, quilles...) ou sur la table d'école.
// Elle n'est dessinée que les premières fois : quand Boulie la dépasse, ça compte comme "vue".
public class HintTrigger : MonoBehaviour
{
    public const int TimesShown = 2;

    [SerializeField] private string key;
    [Tooltip("Dessins à la craie à afficher (enfant déjà posé dans le prefab ou la scène).")]
    [SerializeField] private GameObject chalk;

    public static readonly List<HintTrigger> Active = new List<HintTrigger>();

    private bool shown;
    private bool counted;

    private void OnEnable()
    {
        shown = PlayerPrefs.GetInt("Hint_" + key, 0) < TimesShown;
        counted = false;
        if (chalk != null)
        {
            chalk.SetActive(shown);
        }
        Active.Add(this);
    }

    private void OnDisable()
    {
        Active.Remove(this);
    }

    // Appelé quand Boulie a dépassé la marque.
    public void Passed()
    {
        if (!shown || counted)
        {
            return;
        }
        counted = true;
        PlayerPrefs.SetInt("Hint_" + key, PlayerPrefs.GetInt("Hint_" + key, 0) + 1);
    }
}
