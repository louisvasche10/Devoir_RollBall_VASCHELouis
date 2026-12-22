using System.Collections.Generic;
using UnityEngine;

// À mettre sur tout obstacle mortel (quilles, queues, boulets) avec un collider en trigger :
// si la boule le touche, la partie est finie. Exception : une quille touchée pendant un accélérateur est renversée (STRIKE).
public class DeathTriggerEffect : MonoBehaviour
{
    [Tooltip("Phrase de l'écran de fin quand cet obstacle tue Boulie.")]
    [SerializeField] private string deathMessage = "Boulie a perdu !";

    [Tooltip("Si plus de 0 : Boulie est d'abord éjectée à cette vitesse (m/s), la partie se finit un peu après (queue balançoire).")]
    [SerializeField] private float ejectSpeed = 0f;
    [SerializeField] private float ejectDelay = 0.8f;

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

        if (TryGetComponent(out Quille quille) && player.GetComponent<PlayerBoost>().IsBoosting)
        {
            quille.Knock(player.GetComponent<Rigidbody>().linearVelocity);
            return;
        }

        if (ejectSpeed > 0f)
        {
            Eject(player, other);
            return;
        }

        GameManager.Instance.GameOver(deathMessage);
    }

    private void Eject(PlayerMovement player, Collider ball)
    {
        if (!player.enabled || GameManager.Instance.IsGameOver)
        {
            return;
        }

        // Boulie ne se pilote plus : elle part à l'opposé du point d'impact, vers le haut.
        player.enabled = false;
        Vector3 center = ball.bounds.center;
        Vector3 contact = transform.position;
        foreach (Collider c in GetComponents<Collider>())
        {
            Vector3 p = c.ClosestPoint(center);
            if ((p - center).sqrMagnitude < (contact - center).sqrMagnitude)
            {
                contact = p;
            }
        }
        Vector3 away = center - contact;
        away.y = 0f;
        if (away.sqrMagnitude < 0.01f)
        {
            away = Vector3.right;
        }
        player.GetComponent<Rigidbody>().linearVelocity = away.normalized * ejectSpeed + Vector3.up * ejectSpeed * 0.5f;
        Invoke(nameof(EndGame), ejectDelay);
    }

    private void EndGame()
    {
        GameManager.Instance.GameOver(deathMessage);
    }
}
