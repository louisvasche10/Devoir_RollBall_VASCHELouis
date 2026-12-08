using System.Collections.Generic;
using UnityEngine;

// Posé sur un objet de la piste (poche, boule blanche, quilles...) : l'Announcer affiche son conseil
// quand l'objet arrive devant Boulie, les premières fois seulement.
public class HintTrigger : MonoBehaviour
{
    [SerializeField] private string key;
    [TextArea] [SerializeField] private string message;

    public static readonly List<HintTrigger> Active = new List<HintTrigger>();

    public string Key => key;
    public string Message => message;

    private void OnEnable()
    {
        Active.Add(this);
    }

    private void OnDisable()
    {
        Active.Remove(this);
    }
}
