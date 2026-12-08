using System.Collections.Generic;
using UnityEngine;

// À mettre sur tout obstacle mortel (quilles, queues, boulets) avec un collider en trigger :
// si la boule le touche, la partie est finie. Exception : une quille touchée pendant un boost est renversée (STRIKE).
public class DeathTriggerEffect : MonoBehaviour
{
    [Tooltip("Phrase de l'écran de fin quand cet obstacle tue Boulie.")]
    [SerializeField] private string deathMessage = "Boulie est mort… encore";

    // Obstacles actifs, pour que Boulie prenne peur quand l'un d'eux arrive devant lui.
    public static readonly List<DeathTriggerEffect> Active = new List<DeathTriggerEffect>();

    private void OnEnable()
    {
        Active.Add(this);
    }

    private void OnDisable()
    {
        Active.Remove(this);
    }

    private void OnTriggerEnter(Collider other)
    {
        PlayerMovement player = other.GetComponentInParent<PlayerMovement>();
        if (player == null)
        {
            return;
        }

        if (TryGetComponent(out Quille quille) && IsBoosting(player))
        {
            quille.Knock(player.GetComponent<Rigidbody>().linearVelocity);
            return;
        }

        GameManager.Instance.GameOver(deathMessage);
    }

    // Boost Shift ou flèches d'accélération : dans les deux cas, Boulie fonce.
    private static bool IsBoosting(PlayerMovement player)
    {
        PlayerBoostSpace dash = player.GetComponent<PlayerBoostSpace>();
        PlayerBoost arrows = player.GetComponent<PlayerBoost>();
        return (dash != null && dash.IsBoosting) || (arrows != null && arrows.IsBoosting);
    }
}
