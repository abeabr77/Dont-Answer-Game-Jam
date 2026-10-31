using UnityEngine;
using UnityEngine.AI;

public class Mob : MonoBehaviour
{
    private NavMeshAgent agent;
    public GameObject player;
    [SerializeField] private GameManager manager;
    private bool playerVisible;
    [SerializeField] private bool mobPaused;
    [SerializeField] private float loseDistance = 5f;
    [SerializeField] private float wanderRadius = 25f;
    private float wanderTimer = 5f;

    private AudioSource audio;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        agent = GetComponent<NavMeshAgent>();
        agent.updateRotation = true;
        audio = GetComponent<AudioSource>();

    }

    // Update is called once per frame
    void Update()
    {

        if (Vector3.Distance(transform.position, player.transform.position) > loseDistance)
        {
            playerVisible = false;
        }
        //Debug.Log(Vector3.Distance(transform.position, player.transform.position));

        if (!agent.pathPending && agent.remainingDistance <= agent.stoppingDistance && !playerVisible && !mobPaused)
        {
            wanderTimer = 5;
            mobPaused = true;
        }

        if (mobPaused)
        {
            wanderTimer -= Time.deltaTime;
            if (wanderTimer <= 0)
            {
                mobPaused = false;
                PickNewDestination();

            }
        }

        RaycastHit hit;
        RaycastHit colliderHit;

        if (Physics.SphereCast(transform.position, 0.75f, transform.forward, out hit, 15f))
        {

            if (hit.collider.name == "Player")
            {
                if (Physics.Raycast(transform.position, player.transform.position - transform.position, out colliderHit))
                {

                    if (colliderHit.collider.name != "Player")
                    {
                        mobPaused = true;
                    }
                }
                playerVisible = true;
                mobPaused = false;
            }
        }

        if (playerVisible)
        {
            agent.SetDestination(player.transform.position);
            mobPaused = false;
            if (!audio.isPlaying)
            {
                audio.Play();
            }
        }
        else
        {
            audio.Stop();
        }
    }

    private void PickNewDestination()
    {
        Vector3 randomPoint = transform.position + Random.insideUnitSphere * wanderRadius;

        NavMeshHit hit;

        if (NavMesh.SamplePosition(randomPoint, out hit, wanderRadius, NavMesh.AllAreas))
        {
            agent.SetDestination(hit.position);
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.name == "Player")
        {
            manager.RestartGame(); 
        }
    }
}
