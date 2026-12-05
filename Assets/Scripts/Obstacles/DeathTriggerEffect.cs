using UnityEngine;

// À mettre sur tout obstacle mortel (pics, pièges, boulets) avec un collider en trigger :
// si la boule le touche, la partie est finie.
public class DeathTriggerEffect : MonoBehaviour
{
    private void OnTriggerEnter(Collider other)
    {
        if (other.GetComponentInParent<PlayerMovement>() != null)
        {
            GameManager.Instance.GameOver();
        }
    }
}
