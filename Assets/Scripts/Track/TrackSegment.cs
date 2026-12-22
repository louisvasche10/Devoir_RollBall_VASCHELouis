using System.Collections.Generic;
using UnityEngine;

// Un morceau de piste (sol + décor) construit à la main dans l'éditeur.
// Il contient plusieurs "patterns" : des groupes d'obstacles et de pièces.
// À chaque passage, un seul pattern au hasard est affiché, pour varier la course.
//
// Montage dans l'éditeur :
//   Segment (TrackSegment)
//   ├── Sol et décor (toujours visibles)
//   ├── Pattern_1, Pattern_2... (glissés dans "patterns")
//   └── End : objet vide placé au bout du segment, là où commence le suivant
public class TrackSegment : MonoBehaviour
{
    [Tooltip("Objet vide placé à la fin du segment (le début du suivant).")]
    [SerializeField] private Transform endPoint;

    [Tooltip("0 = segment de départ (jamais réutilisé), 1 = facile, 2 = moyen, 3 = difficile.")]
    [Range(0, 3)] public int difficulty = 1;

    [Tooltip("Variantes d'obstacles et de pièces : une seule est affichée à la fois.")]
    [SerializeField] private GameObject[] patterns;

    public Vector3 EndPosition
    {
        get { return endPoint.position; }
    }

    // Grosses boules du ciel (objets « Planete » du décor) et leur place d'origine.
    private readonly List<Transform> skyBalls = new List<Transform>();
    private readonly List<Vector3> skyBase = new List<Vector3>();

    private void Awake()
    {
        foreach (Transform t in GetComponentsInChildren<Transform>(true))
        {
            if (t.name == "Planete")
            {
                skyBalls.Add(t);
                skyBase.Add(t.localPosition);
            }
        }
    }

    // Choisit un nouveau pattern. withObstacles = false pour un segment calme (début de partie).
    public void Randomize(bool withObstacles)
    {
        // Le même segment revient souvent : ses boules du ciel bougent un peu et tournent à chaque passage.
        for (int i = 0; i < skyBalls.Count; i++)
        {
            skyBalls[i].localPosition = skyBase[i] + new Vector3(Random.Range(-40f, 40f), Random.Range(-30f, 30f), Random.Range(-40f, 40f));
            skyBalls[i].localRotation = Random.rotation;
        }

        foreach (GameObject pattern in patterns)
        {
            pattern.SetActive(false);
        }

        if (!withObstacles || patterns.Length == 0)
        {
            return;
        }

        GameObject chosen = patterns[Random.Range(0, patterns.Length)];

        // Réaffiche les objets ramassés au passage précédent.
        Show<Coin>(chosen);
        Show<JumpCollectible>(chosen);
        Show<AcceleratorEffect>(chosen);

        chosen.SetActive(true);
    }

    private static void Show<T>(GameObject pattern) where T : Component
    {
        foreach (T item in pattern.GetComponentsInChildren<T>(true))
        {
            item.gameObject.SetActive(true);
        }
    }
}
