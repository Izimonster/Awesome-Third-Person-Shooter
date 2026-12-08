using UnityEngine;
using UnityEngine.AI;
using System.Collections.Generic;

public class navscript : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    public Transform target;
    private NavMeshAgent agent;
    private Vector3 destination;
    public List<Transform> nodes;
    public int currentNodeIndex = 0;
    void Start()
    {
        agent = GetComponent<NavMeshAgent>();
        agent.destination = destination;
        GoToNextNode();
    }

    // Update is called once per frame
    void Update()
    {
        // if (Vector3.Distance(destination, target.position) > 1.0f)
        // {
        //     destination = target.position;
        //     agent.destination = destination;
        // }
        if (Vector3.Distance(destination, transform.position) < 5.0f)
        {
            GoToNextNode();
        }
    }

    public void GoToNextNode()
    {
        Debug.Log("Current node index: " + currentNodeIndex);
        destination = nodes[currentNodeIndex].position;
        target = nodes[currentNodeIndex];
        agent.destination = destination;
        currentNodeIndex += 1;
    }
}
