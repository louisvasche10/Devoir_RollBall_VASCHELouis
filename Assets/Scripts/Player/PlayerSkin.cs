using UnityEngine;

// Met le skin choisi dans la boutique sur Boulie (à placer sur l'objet qui a le MeshRenderer).
// Ne crée aucun objet : remplace seulement le maillage et les matériaux par ceux
// du modèle Blender rangé dans Assets/Resources/Skins.
[RequireComponent(typeof(MeshFilter), typeof(MeshRenderer))]
public class PlayerSkin : MonoBehaviour
{
    private void Awake()
    {
        // Boulie de base (gratuite, possédée dès le début) : la boule 3 cartoon.
        string skinId = SkinWallet.SelectedSkin;
        if (string.IsNullOrEmpty(skinId))
        {
            skinId = "boule03";
        }

        GameObject model = Resources.Load<GameObject>("Skins/" + skinId);

        if (model == null)
        {
            Debug.LogWarning("PlayerSkin : modèle introuvable dans Resources/Skins : " + skinId);
            return;
        }

        GetComponent<MeshFilter>().sharedMesh = model.GetComponentInChildren<MeshFilter>().sharedMesh;
        GetComponent<MeshRenderer>().sharedMaterials = model.GetComponentInChildren<MeshRenderer>().sharedMaterials;
    }
}
