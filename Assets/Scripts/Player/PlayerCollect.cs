using UnityEngine;

// Ramasse les pièces, les malus et les bonus de saut touchés par la boule.
// Les objets sont cachés (pas détruits) : le segment de piste les réaffiche
// quand il est recyclé plus loin (voir TrackSegment).
public class PlayerCollect : MonoBehaviour
{
    private void OnTriggerEnter(Collider other)
    {
        Collect(other);
    }

    private void OnCollisionEnter(Collision collision)
    {
        // Rebond fort contre une bande : Boulie a la tête qui tourne.
        if (collision.collider.name == "Bande collision" && Mathf.Abs(collision.relativeVelocity.x) > 6f)
        {
            BoulieFace.Dizzy();
        }

        Collect(collision.collider);
    }

    // Le collider touché peut être un enfant du modèle : on cherche le composant dans ses parents.
    private void Collect(Collider other)
    {
        Coin coin = other.GetComponentInParent<Coin>();
        if (coin != null)
        {
            coin.PlaySound();
            ScoreManager.AddCoins(1);
            BoulieFace.Happy();
            coin.gameObject.SetActive(false);
            return;
        }

        Malus malus = other.GetComponentInParent<Malus>();
        if (malus != null)
        {
            malus.PlaySound();
            ScoreManager.AddCoins(-1);
            BoulieFace.Dizzy();
            malus.gameObject.SetActive(false);
            return;
        }

        JumpCollectible jump = other.GetComponentInParent<JumpCollectible>();
        if (jump != null)
        {
            PlayerJump.AddJump();
            BoulieFace.Happy();
            Announcer.Show("+1 SAUT  (Espace)", new Color(0.35f, 0.9f, 1f));
            jump.gameObject.SetActive(false);
        }
    }
}
