using UnityEngine;

// Garde un dessin à la craie lisible quand son segment est en miroir (échelle X à -1).
public class AntiMiroir : MonoBehaviour
{
    private void OnEnable()
    {
        if (transform.lossyScale.x < 0f)
        {
            Vector3 s = transform.localScale;
            s.x = -s.x;
            transform.localScale = s;
        }
    }
}
