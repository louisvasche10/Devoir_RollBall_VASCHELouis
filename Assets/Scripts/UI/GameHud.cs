using UnityEngine;
using UnityEngine.Serialization;
using TMPro;

// HUD pendant la partie : distance parcourue et score.
public class GameHud : MonoBehaviour
{
    [Header("Textes du HUD")]
    [FormerlySerializedAs("timerText")]
    [SerializeField] private TMP_Text distanceText;
    [SerializeField] private TMP_Text scoreText;

    private void Update()
    {
        distanceText.text = Mathf.FloorToInt(ScoreManager.Distance) + " m";

        // Score en gros, pièces en dessous en plus petit et en doré.
        string multiplier = ScoreManager.Multiplier > 1 ? " <color=#FFD54A>x" + ScoreManager.Multiplier + "</color>" : "";
        scoreText.text = Lang.T("Score : ", "Score: ") + ScoreManager.Score + multiplier
            + "\n<size=65%><color=#FFD54A>" + Lang.T("Pièces : ", "Coins: ") + ScoreManager.Coins + "</color></size>";
    }
}
