using TMPro;
using UnityEngine;
using UnityEngine.UI;

// Bouton des Options : passe le jeu de l'anglais au français et inversement.
[RequireComponent(typeof(Button))]
public class LangButton : MonoBehaviour
{
    [SerializeField] private TMP_Text label;

    private void Awake()
    {
        GetComponent<Button>().onClick.AddListener(Lang.Toggle);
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
        label.text = Lang.T("Langue : Français", "Language: English");
    }
}
