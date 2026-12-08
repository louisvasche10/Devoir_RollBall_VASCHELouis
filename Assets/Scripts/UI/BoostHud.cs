using UnityEngine;
using UnityEngine.UI;

// Jauge de boost en forme de queue de billard : elle se remplit de craie bleue pendant la recharge.
public class BoostHUD : MonoBehaviour
{
    [Header("Boost HUD")]
    [SerializeField] private Image barFill;
    [SerializeField] private Graphic keyCap;
    [SerializeField] private Color idleColor = new Color(1f, 1f, 1f, 0.35f);
    [SerializeField] private Color readyColor = new Color(0.56f, 0.85f, 1f);

    private PlayerBoostSpace playerBoost;

    private void Start()
    {
        playerBoost = FindFirstObjectByType<PlayerBoostSpace>();
    }

    private void Update()
    {
        barFill.fillAmount = playerBoost.BoostAmount;
        // La touche s'allume quand le boost est prêt : c'est le moment d'appuyer.
        keyCap.color = playerBoost.BoostAmount >= 1f && !playerBoost.IsBoosting ? readyColor : idleColor;
    }
}
