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
        scoreText.text = "Score : " + ScoreManager.Score
            + "\n<size=65%><color=#FFD54A>Pièces : " + ScoreManager.Coins + "</color></size>";
    }
}
