
using UnityEngine;

// Ce script permet de contrôler l'ouverture
// d'une porte dans un environnement 3D.
//
// Fonctionnement :
// 1. Identifier la partie mobile de la porte.
// 2. Mémoriser sa position initiale (fermée).
// 3. Calculer sa position lorsqu'elle est ouverte.
// 4. Déplacer progressivement la porte vers
//    la position souhaitée.
// 5. Déclencher l'ouverture avec la méthode Ouvrir().

public class PorteSortie3D : MonoBehaviour
{
    [SerializeField] private Transform battant;

    [SerializeField]
    private Vector3 decalageOuverture = new Vector3(0f, 3f, 0f);

    [SerializeField] private float vitesse = 2f;

    private Vector3 positionFermee;

    private Vector3 positionOuverte;


    private bool ouverte;


    public void Configurer(Transform nouveauBattant)
    {
        // Enregistrer la référence au battant.
        battant = nouveauBattant;
    }

    private void Start()
    {

        if (battant == null)
        {
            return;
        }

        positionFermee = battant.localPosition;

        positionOuverte =
            positionFermee + decalageOuverture;
    }

    private void Update()
    {
        if (battant == null)
        {
            return;
        }
        Vector3 cible = ouverte
            ? positionOuverte
            : positionFermee;
        battant.localPosition = Vector3.MoveTowards(
            battant.localPosition,
            cible,
            vitesse * Time.deltaTime
        );
    }
    public void Ouvrir()
    {
        ouverte = true;
    }
}
