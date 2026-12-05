using UnityEngine;

// Piste infinie sans rien créer en jeu : les segments sont déjà posés dans la scène.
// Quand le joueur a dépassé le segment le plus ancien, celui-ci est déplacé
// au bout de la piste et reçoit un nouveau pattern d'obstacles (recyclage).
public class TrackGenerator : MonoBehaviour
{
    [SerializeField] private Transform player;

    [Tooltip("Segments de la scène, dans l'ordre. Ils sont alignés automatiquement au lancement.")]
    [SerializeField] private TrackSegment[] segments;

    [Tooltip("Nombre de segments sans obstacles au début de la partie.")]
    [SerializeField] private int calmSegmentsAtStart = 2;

    [Tooltip("Distance derrière le joueur avant de recycler un segment (la caméra ne doit plus le voir).")]
    [SerializeField] private float recycleDistance = 15f;

    // Index du segment le plus en arrière (le prochain à recycler).
    private int oldestIndex;

    private void Start()
    {
        // Aligne les segments bout à bout à partir du premier.
        for (int i = 0; i < segments.Length; i++)
        {
            if (i > 0)
            {
                segments[i].transform.position = segments[i - 1].EndPosition;
            }

            segments[i].Randomize(i >= calmSegmentsAtStart);
        }
    }

    // shortcut: la piste avance sans fin en Z ; au-delà de ~50 km la précision des float
    // fait trembler la physique. Si des parties durent aussi longtemps, ramener le monde vers 0.
    private void Update()
    {
        TrackSegment oldest = segments[oldestIndex];

        if (player.position.z < oldest.EndPosition.z + recycleDistance)
        {
            return;
        }

        TrackSegment newest = segments[(oldestIndex + segments.Length - 1) % segments.Length];

        oldest.transform.position = newest.EndPosition;
        oldest.Randomize(true);

        oldestIndex = (oldestIndex + 1) % segments.Length;
    }
}
