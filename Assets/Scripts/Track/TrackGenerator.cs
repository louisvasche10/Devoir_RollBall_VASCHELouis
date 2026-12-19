using System.Collections.Generic;
using UnityEngine;

// Piste infinie sans rien créer en jeu : tous les segments sont déjà posés dans la scène.
// Quelques segments sont sur la piste, les autres attendent cachés (réserve).
// Quand le joueur a dépassé le plus ancien, il est caché et un segment de la réserve,
// choisi selon la distance parcourue (facile -> moyen -> difficile), est posé au bout.
public class TrackGenerator : MonoBehaviour
{
    [SerializeField] private Transform player;

    [Tooltip("Segment de départ (calme), utilisé une seule fois.")]
    [SerializeField] private TrackSegment startSegment;

    [Tooltip("Chemin du tuto : remplace le segment de départ tant que le tuto n'est pas fini.")]
    [SerializeField] private TrackSegment tutoSegment;

    [Tooltip("Tous les autres segments de la scène.")]
    [SerializeField] private TrackSegment[] segments;

    [Tooltip("Nombre de segments posés en même temps devant le joueur.")]
    [SerializeField] private int segmentsOnTrack = 4;

    [Tooltip("Distance derrière le joueur avant de recycler un segment (la caméra ne doit plus le voir).")]
    [SerializeField] private float recycleDistance = 100f;

    [Header("Difficulté (en mètres parcourus)")]
    [Tooltip("À partir de cette distance, les segments moyens peuvent sortir.")]
    [SerializeField] private float mediumFrom = 500f;
    [Tooltip("À partir de cette distance, les segments difficiles peuvent sortir.")]
    [SerializeField] private float hardFrom = 1500f;

    // Segments posés, du plus ancien au plus récent.
    private readonly Queue<TrackSegment> onTrack = new Queue<TrackSegment>();
    private readonly List<TrackSegment> reserve = new List<TrackSegment>();
    private TrackSegment newest;
    private float startZ;

    private void Start()
    {
        startZ = player.position.z;
        reserve.AddRange(segments);
        foreach (TrackSegment s in segments)
        {
            s.gameObject.SetActive(false);
        }

        bool tuto = tutoSegment != null && TutoPath.Pending;
        if (tutoSegment != null)
        {
            tutoSegment.gameObject.SetActive(tuto);
            startSegment.gameObject.SetActive(!tuto);
            if (tuto)
            {
                startSegment = tutoSegment;
                // La difficulté se compte après le tuto : il est suivi de segments faciles, comme une partie normale.
                startZ = tutoSegment.EndPosition.z;
            }
        }

        startSegment.Randomize(false);
        onTrack.Enqueue(startSegment);
        newest = startSegment;

        // Après le tuto, Boulie atterrit du tremplin : le premier segment est calme.
        PlaceNext(!tuto);
        while (onTrack.Count < segmentsOnTrack)
        {
            PlaceNext(true);
        }
    }

    // shortcut: la piste avance sans fin en Z ; au-delà de ~50 km la précision des float
    // fait trembler la physique. Si des parties durent aussi longtemps, ramener le monde vers 0.
    private void Update()
    {
        TrackSegment oldest = onTrack.Peek();
        if (player.position.z < oldest.EndPosition.z + recycleDistance)
        {
            return;
        }

        onTrack.Dequeue();
        oldest.gameObject.SetActive(false);
        if (oldest != startSegment)
        {
            reserve.Add(oldest);
        }

        PlaceNext(true);
    }

    private void PlaceNext(bool withObstacles)
    {
        TrackSegment next = Pick();
        reserve.Remove(next);

        next.transform.position = newest.EndPosition;
        next.gameObject.SetActive(true);
        next.Randomize(withObstacles);

        onTrack.Enqueue(next);
        newest = next;
    }

    // Tire au hasard parmi les segments de la réserve autorisés à cette distance,
    // en favorisant ceux du niveau de difficulté le plus haut débloqué.
    private TrackSegment Pick()
    {
        float distance = newest.EndPosition.z - startZ;
        int maxDifficulty = distance >= hardFrom ? 3 : distance >= mediumFrom ? 2 : 1;

        var allowed = new List<TrackSegment>();
        foreach (TrackSegment s in reserve)
        {
            if (s.difficulty <= maxDifficulty)
            {
                allowed.Add(s);
                // Deux chances de plus pour le niveau le plus dur débloqué.
                if (s.difficulty == maxDifficulty)
                {
                    allowed.Add(s);
                    allowed.Add(s);
                }
            }
        }

        // Réserve vide pour ce niveau (ne devrait pas arriver avec 10 segments) : on prend n'importe lequel.
        if (allowed.Count == 0)
        {
            allowed.AddRange(reserve);
        }

        return allowed[Random.Range(0, allowed.Count)];
    }
}
