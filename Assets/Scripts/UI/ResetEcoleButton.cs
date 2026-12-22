using TMPro;
using UnityEngine;
using UnityEngine.UI;

// Bouton des Options : la prochaine partie recommence par le chemin du tuto.
[RequireComponent(typeof(Button))]
public class ResetEcoleButton : MonoBehaviour
{
    [SerializeField] private TMP_Text label;

    private void Awake()
    {
        GetComponent<Button>().onClick.AddListener(ResetEcole);
    }

    private void ResetEcole()
    {
        TutoPath.SetDone(false);
        label.text = Lang.T("C'est noté !", "Got it!");
    }
}
