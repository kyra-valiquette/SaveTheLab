
using UnityEngine;

// Ce script permet de créer une zone dangereuse en 3D.
// Le joueur est téléporté au point de réapparition
// lorsqu'il entre dans la zone.

public class ZoneDangereuse3D : MonoBehaviour
{
    [SerializeField] private Transform pointReapparition;

    public void Configurer(Transform point)
    {
        pointReapparition = point;
    }

    private void OnTriggerEnter(Collider autre)
    {
        // Récupérer le CharacterController du joueur.
        CharacterController controller =
            autre.GetComponentInParent<CharacterController>();

        if (controller == null ||
            !controller.CompareTag("Player") ||
            pointReapparition == null)
        {
            return;
        }

        // Désactiver temporairement le contrôleur
        // pour permettre la téléportation.
        controller.enabled = false;

        // Téléporter le joueur au point de réapparition.
        controller.transform.position = pointReapparition.position;

        // Réactiver le contrôleur.
        controller.enabled = true;
    }
}
