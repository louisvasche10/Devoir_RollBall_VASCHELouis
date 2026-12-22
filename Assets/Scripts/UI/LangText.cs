using TMPro;
using UnityEngine;

// Sur un texte fixe d'une scène ou d'un prefab (écrit en français) : l'affiche dans la langue choisie.
[RequireComponent(typeof(TMP_Text))]
public class LangText : MonoBehaviour
{
    private TMP_Text label;
    private string french;

    private void Awake()
    {
        label = GetComponent<TMP_Text>();
        french = label.text;
    }

    private void OnEnable()
    {
        Lang.Changed += Refresh;
        Refresh();
    }

    private void OnDisable()
    {
        Lang.Changed -= Refresh;
    }

    private void Refresh()
    {
        label.text = Lang.T(french);
    }
}
