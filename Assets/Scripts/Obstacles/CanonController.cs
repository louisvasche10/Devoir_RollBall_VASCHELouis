using UnityEngine;

// Canon qui tire des boulets (prefab CanonBall) à intervalle régulier.
// Ne tire que lorsqu'il est actif : s'arrête quand son segment est caché.
public class CanonController : MonoBehaviour
{
    [Header("Canon")]
    [SerializeField] private GameObject canonBallPrefab;
    [SerializeField] private Transform canonBallSpawnPoint;
    [Tooltip("Temps entre deux tirs, en secondes.")]
    [SerializeField] private float fireRate = 2f;

    private void OnEnable()
    {
        InvokeRepeating(nameof(Fire), 0f, fireRate);
    }

    private void OnDisable()
    {
        CancelInvoke(nameof(Fire));
    }

    private void Fire()
    {
        Sfx.PlayNear(Sfx.Son.Canon, canonBallSpawnPoint.position, 35f);
        GameObject ball = Instantiate(canonBallPrefab, canonBallSpawnPoint.position, canonBallSpawnPoint.rotation);
        // Le boulet sort par la bouche du canon : vrai quelle que soit la rotation ou le miroir du segment.
        Vector3 direction = canonBallSpawnPoint.position - transform.position;
        direction.y = 0f;
        ball.GetComponent<CanonBall>().Launch(direction.normalized);
    }
}
