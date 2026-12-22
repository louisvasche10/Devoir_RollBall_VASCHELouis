using UnityEngine;

// Ramasse les pièces et les bonus de saut touchés par la boule.
// Les objets sont cachés (pas détruits) : le segment de piste les réaffiche
// quand il est recyclé plus loin (voir TrackSegment).
public class PlayerCollect : MonoBehaviour
{
    // Gamme majeure (demi-tons) : chaque pièce ramassée à la suite joue la note d'au-dessus.
    private static readonly int[] Notes = { 0, 2, 4, 5, 7, 9, 11, 12 };

    private int coinStreak;
    private float lastCoinTime = -10f;

    private void OnTriggerEnter(Collider other)
    {
        Collect(other);
    }

    private void OnCollisionEnter(Collision collision)
    {
        // Rebond fort contre une bande : Boulie a la tête qui tourne.
        if (collision.collider.name == "Bande collision")
        {
            float hit = Mathf.Abs(collision.relativeVelocity.x);
            Sfx.Play(Sfx.Son.Bande, Mathf.InverseLerp(1.5f, 15f, hit));
            if (hit > 6f)
            {
                BoulieFace.Dizzy();
            }
        }

        Collect(collision.collider);
    }

    // Le collider touché peut être un enfant du modèle : on cherche le composant dans ses parents.
    private void Collect(Collider other)
    {
        Coin coin = other.GetComponentInParent<Coin>();
        if (coin != null)
        {
            coinStreak = Time.time - lastCoinTime < 0.6f ? Mathf.Min(coinStreak + 1, Notes.Length - 1) : 0;
            lastCoinTime = Time.time;
            coin.PlaySound(Mathf.Pow(2f, Notes[coinStreak] / 12f));
            ScoreManager.AddCoins(1);
            BoulieFace.Happy();
            coin.gameObject.SetActive(false);
            return;
        }

        JumpCollectible jump = other.GetComponentInParent<JumpCollectible>();
        if (jump != null)
        {
            PlayerJump.AddJump();
            BoulieFace.Happy();
            Announcer.Show(Lang.T("+1 SAUT", "+1 JUMP"), new Color(0.35f, 0.9f, 1f));
            jump.gameObject.SetActive(false);
        }
    }
}
