using UnityEngine;

// Triangle qui tombe : son ombre rouge grandit sur le tapis, puis le triangle s'écrase, reste au sol et remonte.
// Mortel seulement quand il est au sol (le trigger n'est actif qu'à ce moment).
public class TriangleTombe : MonoBehaviour
{
    [SerializeField] private Transform rack;
    [SerializeField] private Collider killZone;
    [SerializeField] private Transform shadow;
    [SerializeField] private float height = 18f;
    [SerializeField] private float waitTime = 1.5f;
    [SerializeField] private float warnTime = 1.2f;
    [SerializeField] private float fallTime = 0.25f;
    [SerializeField] private float groundTime = 1.6f;
    [SerializeField] private float riseTime = 1f;

    private float timer;
    private bool landed;

    private void OnEnable()
    {
        timer = Random.Range(0f, waitTime);
        Place(height, 0f);
    }

    private void Update()
    {
        timer += Time.deltaTime;
        float t = timer;

        if ((t -= waitTime) < 0f)
        {
            Place(height, 0f);
        }
        else if ((t -= warnTime) < 0f)
        {
            Place(height, 1f + t / warnTime); // l'ombre grandit : attention !
        }
        else if ((t -= fallTime) < 0f)
        {
            Place(Mathf.Lerp(0f, height, -t / fallTime), 1f);
            landed = false;
        }
        else if ((t -= groundTime) < 0f)
        {
            Place(0f, 1f);
            if (!landed)
            {
                landed = true;
                Sfx.PlayNear(Sfx.Son.Triangle, rack.position);
            }
        }
        else if ((t -= riseTime) < 0f)
        {
            Place(Mathf.Lerp(height, 0f, -t / riseTime), 0.3f);
        }
        else
        {
            timer = 0f;
        }
    }

    private void Place(float y, float warning)
    {
        rack.localPosition = new Vector3(0f, y, 0f);
        killZone.enabled = y < 1f;
        shadow.localScale = Vector3.one * Mathf.Lerp(0.2f, 1f, warning);
        shadow.gameObject.SetActive(warning > 0f);
    }
}
