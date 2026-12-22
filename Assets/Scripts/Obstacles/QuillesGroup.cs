using System.Collections;
using UnityEngine;

// Groupe de quilles : une quille renversée fait tomber ses voisines (domino), chacune rapporte une pièce,
// toutes renversées = STRIKE et bonus.
public class QuillesGroup : MonoBehaviour
{
    [SerializeField] private int strikeBonus = 5;
    [Tooltip("Une quille renversée fait tomber celles à moins de cette distance.")]
    [SerializeField] private float dominoDistance = 2f;

    private int down;

    private void OnEnable()
    {
        down = 0;
    }

    public void OnPinDown(Quille pin, Vector3 velocity)
    {
        down++;
        ScoreManager.AddCoins(1);
        BoulieFace.Happy();
        Quille[] pins = GetComponentsInChildren<Quille>();
        if (down == pins.Length)
        {
            ScoreManager.AddCoins(strikeBonus);
            Sfx.Play(Sfx.Son.Strike);
            CameraFollow.Shake(0.3f, 0.4f);
            Announcer.Show(Lang.T("STRIKE !  +", "STRIKE!  +") + (strikeBonus + down), new Color(1f, 0.84f, 0.29f));
            return;
        }
        StartCoroutine(Domino(pin, velocity, pins));
    }

    private IEnumerator Domino(Quille pin, Vector3 velocity, Quille[] pins)
    {
        yield return new WaitForSeconds(0.06f);
        foreach (Quille other in pins)
        {
            if (!other.IsDown && Vector3.Distance(other.transform.position, pin.transform.position) < dominoDistance)
            {
                other.Knock(velocity);
            }
        }
    }
}
