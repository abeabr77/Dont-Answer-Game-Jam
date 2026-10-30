using System;
using UnityEngine;
using UnityEngine.AI;

public class Mob : MonoBehaviour
{
    private NavMeshAgent agent;
    public GameObject player;
    private bool playerVisible;
    [SerializeField] private float loseDistance = 5f;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        agent = GetComponent<NavMeshAgent>();
        playerVisible = true;

    }

    // Update is called once per frame
    void Update()
    {
        RaycastHit hit;

        if (playerVisible)
        {
            agent.SetDestination(player.transform.position);
        }

        if (Vector3.Distance(transform.position, player.transform.position) > loseDistance)
        {
            playerVisible = false;
        }

        Debug.Log(Vector3.Distance(transform.position, player.transform.position));
        

        Debug.DrawLine(transform.position, player.transform.position, Color.red);
        Physics.Raycast(transform.position, player.transform.position - transform.position, out hit, 50f);



        
    }
}
