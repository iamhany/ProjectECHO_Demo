using UnityEngine;
using UnityEngine.AI;

public class SmartFollowerAI : MonoBehaviour
{
    public float detectionRange = 30f;
    public float stopDistance = 1.5f;

    private NavMeshAgent agent;
    private Transform player;

    void Start()
    {
        agent = GetComponent<NavMeshAgent>();

        GameObject playerObj = GameObject.FindGameObjectWithTag("Player");
        if (playerObj != null)
        {
            player = playerObj.transform;
        }
        else
        {
            Debug.LogError("SmartFollowerAI: No object with Tag 'Player' found!");
        }

        if (!agent.isOnNavMesh)
        {
            Debug.LogWarning("SmartFollowerAI: Agent is NOT on a NavMesh at Start.");
        }
    }

    void Update()
    {
        if (agent == null || player == null) return;

        // If somehow not on a NavMesh, do nothing (prevents ResetPath errors)
        if (!agent.isOnNavMesh) return;

        float distance = Vector3.Distance(transform.position, player.position);

        if (distance <= detectionRange)
        {
            if (distance > stopDistance)
            {
                agent.SetDestination(player.position);
            }
            else
            {
                if (agent.hasPath)
                    agent.ResetPath();
            }
        }
        else
        {
            if (agent.hasPath)
                agent.ResetPath();
        }
    }
}
