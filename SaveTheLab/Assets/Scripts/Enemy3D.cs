
using UnityEngine;

public class Ennemi3D : MonoBehaviour
{
    [Header("Patrouille")]
    [SerializeField] private Transform[] waypoints;
    [SerializeField] private float vitessePatrouille = 2f;

    [Header("Poursuite")]
    [SerializeField] private float rayonDetection = 4f;
    [SerializeField] private float vitessePoursuite = 4f;
    [SerializeField] private float distanceCapture = 1.2f;

    [Header("Joueur")]
    [SerializeField] private Transform pointSpawn;

    private Transform joueur;
    private CharacterController controleurJoueur;

    private int indexWaypoint = 0;
    private int direction = 1;
    private bool poursuitJoueur = false;

    private void Start()
    {
        GameObject objetJoueur =
            GameObject.FindGameObjectWithTag("Player");

        if (objetJoueur != null)
        {
            joueur = objetJoueur.transform;

            controleurJoueur =
                objetJoueur.GetComponent<CharacterController>();
        }
    }

    private void Update()
    {
        if (joueur == null || waypoints.Length == 0)
            return;

        float distanceJoueur = Vector3.Distance(
            transform.position,
            joueur.position
        );

        // Vérifier si le joueur est à proximité.
        poursuitJoueur = distanceJoueur <= rayonDetection;

        if (poursuitJoueur)
        {
            PoursuivreJoueur();

            if (distanceJoueur <= distanceCapture)
            {
                ReapparaitreJoueur();
            }
        }
        else
        {
            Patrouiller();
        }
    }

    
    private void Patrouiller()
    {
        Transform cible = waypoints[indexWaypoint];

        DeplacerVers(cible.position, vitessePatrouille);

        float distance = Vector3.Distance(
            transform.position,
            cible.position
        );

        if (distance < 0.2f)
        {
            indexWaypoint += direction;

            // Reverse direction at either endpoint.
            if (indexWaypoint >= waypoints.Length - 1)
            {
                direction = -1;
            }
            else if (indexWaypoint <= 0)
            {
                direction = 1;
            }
        }
    }


    private void PoursuivreJoueur()
    {
        DeplacerVers(joueur.position, vitessePoursuite);
    }

    private void DeplacerVers(Vector3 destination, float vitesse)
    {
        Vector3 direction = destination - transform.position;

        direction.y = 0f;

        if (direction.sqrMagnitude > 0.001f)
        {
            Quaternion rotation = Quaternion.LookRotation(direction);

            transform.rotation = Quaternion.Slerp(
                transform.rotation,
                rotation,
                8f * Time.deltaTime
            );

            transform.position = Vector3.MoveTowards(
                transform.position,
                destination,
                vitesse * Time.deltaTime
            );
        }
    }

    private void ReapparaitreJoueur()
    {
        if (controleurJoueur == null || pointSpawn == null)
            return;

        controleurJoueur.enabled = false;

        controleurJoueur.transform.position =
            pointSpawn.position;

        controleurJoueur.transform.rotation =
            pointSpawn.rotation;

        controleurJoueur.enabled = true;
    }
}
