using UnityEngine;

// Suit la boule en gardant l'écart de départ entre la caméra et la cible.
// La hauteur est lissée : sauts, chutes d'étage et poches ne font plus sauter l'image.
// CameraFollow.Shake : tremblement (mort, accélérateur, « Plus vite ! »…), en temps réel pour marcher jeu figé.
public class CameraFollow : MonoBehaviour
{
    [SerializeField] private Transform target;
    [Tooltip("Temps (s) pour rattraper un changement de hauteur.")]
    [SerializeField] private float heightSmoothTime = 0.15f;

    private static CameraFollow instance;

    private Vector3 offset;
    private float heightVelocity;
    private float smoothY;
    private float shakeStrength, shakeDuration, shakeTime;

    private void Awake()
    {
        instance = this;
    }

    private void Start()
    {
        offset = transform.position - target.position;
        smoothY = transform.position.y;
    }

    // Un tremblement plus faible ne coupe pas celui en cours.
    public static void Shake(float strength, float duration)
    {
        if (instance != null && strength >= instance.CurrentShake())
        {
            instance.shakeStrength = strength;
            instance.shakeDuration = instance.shakeTime = duration;
        }
    }

    private float CurrentShake() => shakeTime > 0f ? shakeStrength * shakeTime / shakeDuration : 0f;

    // LateUpdate : après le déplacement du joueur, pour éviter les saccades.
    private void LateUpdate()
    {
        Vector3 position = target.position + offset;
        smoothY = Mathf.SmoothDamp(smoothY, position.y, ref heightVelocity, heightSmoothTime);
        position.y = smoothY;

        if (shakeTime > 0f)
        {
            position += Random.insideUnitSphere * CurrentShake();
            shakeTime -= Time.unscaledDeltaTime;
        }

        transform.position = position;
    }
}
