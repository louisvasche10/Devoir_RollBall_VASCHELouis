using UnityEngine;

// Ramasse les pièces, les malus et les bonus de saut touchés par la boule.
// Les objets sont cachés (pas détruits) : le segment de piste les réaffiche
// quand il est recyclé plus loin (voir TrackSegment).
public class PlayerCollect : MonoBehaviour
{
    private void OnTriggerEnter(Collider other)
    {
        Collect(other.gameObject);
    }

    private void OnCollisionEnter(Collision collision)
    {
        Collect(collision.gameObject);
    }

    private void Collect(GameObject item)
    {
        if (item.TryGetComponent(out Coin coin))
        {
            coin.PlaySound();
            ScoreManager.AddCoins(1);
            item.SetActive(false);
        }
        else if (item.TryGetComponent(out Malus malus))
        {
            malus.PlaySound();
            ScoreManager.AddCoins(-1);
            item.SetActive(false);
        }
        else if (item.TryGetComponent(out JumpCollectible _))
        {
            PlayerJump.AddJump();
            item.SetActive(false);
        }
    }
}
