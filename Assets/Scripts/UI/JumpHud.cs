using UnityEngine;
using TMPro;

// Compteur de sauts : visible seulement quand Boulie a au moins un saut en réserve.
public class JumpHUD : MonoBehaviour
{
    [Header("Jump HUD")]
    [SerializeField] private TMP_Text jumpCountText;
    [SerializeField] private CanvasGroup group;

    private void Update()
    {
        jumpCountText.text = "×" + PlayerJump.JumpCount;
        float target = PlayerJump.JumpCount > 0 ? 1f : 0f;
        group.alpha = Mathf.MoveTowards(group.alpha, target, 4f * Time.unscaledDeltaTime);
    }
}
