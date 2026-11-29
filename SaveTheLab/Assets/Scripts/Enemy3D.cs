
using UnityEngine;

public class Ennemi3D : MonoBehaviour
{
    [Header("Patrouille")]
    [SerializeField] private Transform[] waypoints;
    [SerializeField] private float vitessePatrouille = 2f;
    [SerializeField] private Animator animator;

    [Header("Poursuite")]
    [SerializeField] private float rayonDetection = 10f;
    [SerializeField] private float rayonPerte = 14f;
    [SerializeField] private float vitessePoursuite = 5f;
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

        if (animator == null)
        {
            animator = GetComponentInChildren<Animator>();
        }
    }

    private void Update()
    {
        if (joueur == null || waypoints == null || waypoints.Length == 0)
            return;

        Vector3 directionJoueur = joueur.position - transform.position;
        directionJoueur.y = 0f;
        float distanceJoueur = directionJoueur.magnitude;

        // Detection et maintien de la poursuite.
        if (!poursuitJoueur && distanceJoueur <= rayonDetection)
        {
            poursuitJoueur = true;
        }
        else if (poursuitJoueur && distanceJoueur >= rayonPerte)
        {
            poursuitJoueur = false;
        }

        if (poursuitJoueur)
        {
            animator.SetFloat("Speed", 1f);

            PoursuivreJoueur();

            if (distanceJoueur <= distanceCapture && ReapparaitreJoueur())
            {
                poursuitJoueur = false;
                indexWaypoint = TrouverWaypointLePlusProche();
                return;
            }
        }
        else
        {
            Patrouiller();
        }
    }

    private void Patrouiller()
    {
        animator.SetFloat("Speed", 0.5f);

        Transform cible = waypoints[indexWaypoint];

        DeplacerVers(cible.position, vitessePatrouille);

        Vector3 distanceVersCible = cible.position - transform.position;
        distanceVersCible.y = 0f;

        if (distanceVersCible.magnitude < 0.2f)
        {
            animator.SetFloat("Speed", 0f);

            if (waypoints.Length == 1)
                return;

            indexWaypoint += direction;

            if (indexWaypoint >= waypoints.Length - 1)
            {
                indexWaypoint = waypoints.Length - 1;
                direction = -1;
            }
            else if (indexWaypoint <= 0)
            {
                indexWaypoint = 0;
                direction = 1;
            }
        }
    }

    private int TrouverWaypointLePlusProche()
    {
        int waypointLePlusProche = 0;
        float distanceMinimale = float.MaxValue;

        for (int i = 0; i < waypoints.Length; i++)
        {
            Vector3 distance = waypoints[i].position - transform.position;
            distance.y = 0f;
            float distanceCarree = distance.sqrMagnitude;

            if (distanceCarree < distanceMinimale)
            {
                distanceMinimale = distanceCarree;
                waypointLePlusProche = i;
            }
        }

        if (waypointLePlusProche == 0)
            direction = 1;
        else if (waypointLePlusProche == waypoints.Length - 1)
            direction = -1;

        return waypointLePlusProche;
    }

    private void PoursuivreJoueur()
    {
        DeplacerVers(joueur.position, vitessePoursuite);
    }

    private void DeplacerVers(Vector3 destination, float vitesse)
    {
        destination.y = transform.position.y;
        Vector3 direction = destination - transform.position;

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

    private bool ReapparaitreJoueur()
    {
        if (controleurJoueur == null || pointSpawn == null)
            return false;

        controleurJoueur.enabled = false;

        controleurJoueur.transform.position =
            pointSpawn.position;

        controleurJoueur.transform.rotation =
            pointSpawn.rotation;

        controleurJoueur.enabled = true;
        return true;
    }
}
