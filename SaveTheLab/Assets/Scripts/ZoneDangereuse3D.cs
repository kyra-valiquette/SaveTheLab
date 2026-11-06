
using UnityEngine;

// Ce script permet de créer une zone dangereuse en 3D.
//
// Fonctionnement :
// 1. Détecter si le joueur entre dans la zone dangereuse.
// 2. Vérifier que le joueur possède un Rigidbody.
// 3. Téléporter le joueur à un point de réapparition.
// 4. Annuler ses vitesses linéaire et angulaire
//    pour éviter qu'il continue à se déplacer.

public class ZoneDangereuse3D : MonoBehaviour
{
    // Référence au point où le joueur doit réapparaître.
    //
    // Transform permet d'accéder à la position
    // du point de réapparition dans la scène.
    //
    // SerializeField permet de définir ce point
    // directement dans l'Inspector de Unity.
    [SerializeField] private Transform pointReapparition;

    // Méthode publique permettant de définir
    // le point de réapparition par programmation.
    //
    // Paramètre :
    // point : Transform représentant le point
    //         où le joueur doit être téléporté.
    public void Configurer(Transform point)
    {
        // Enregistrer le nouveau point de réapparition.
        pointReapparition = point;
    }

    // OnTriggerEnter() est appelée lorsqu'un Collider
    // entre dans la zone Trigger de cet objet.
    //
    // Le paramètre "autre" représente le Collider
    // de l'objet qui entre dans la zone dangereuse.
    private void OnTriggerEnter(Collider autre)
    {
        if (!autre.CompareTag("Player") ||
            pointReapparition == null)
        {
            return;
        }

        Rigidbody rb = autre.attachedRigidbody;

        if (rb == null)
        {
            return;
        }

        // Téléporter le joueur au point de réapparition.
        rb.position = pointReapparition.position;

        // Réinitialiser les vitesses uniquement si
        // le Rigidbody n'est pas cinématique.
        if (!rb.isKinematic)
        {
            rb.linearVelocity = Vector3.zero;
            rb.angularVelocity = Vector3.zero;
        }
    }
}
