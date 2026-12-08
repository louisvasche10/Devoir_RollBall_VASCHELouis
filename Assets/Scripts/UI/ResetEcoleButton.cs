using TMPro;
using UnityEngine;
using UnityEngine.UI;

// Bouton des Options : réaffiche la table d'école, les marques à la craie et les moments d'école.
[RequireComponent(typeof(Button))]
public class ResetEcoleButton : MonoBehaviour
{
    [SerializeField] private TMP_Text label;

    private static readonly string[] Hints = { "ecole", "poche", "saut", "malus", "quilles" };

    private void Awake()
    {
        GetComponent<Button>().onClick.AddListener(ResetEcole);
    }

    private void ResetEcole()
    {
        foreach (string h in Hints)
        {
            PlayerPrefs.DeleteKey("Hint_" + h);
        }
        foreach (string l in MomentEcole.Lessons)
        {
            PlayerPrefs.DeleteKey("Ecole_" + l);
        }
        PlayerPrefs.Save();
        label.text = "C'est noté !";
    }
}
