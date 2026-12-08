using UnityEngine;

public class EnemyAIPatrol : MonoBehaviour
{
    public Transform[] patrolPoints;
    public Transform player;

    public float detectionRange = 8f;

    private UnityEngine.AI.NavMeshAgent agent;
    private bool chasing = false;

    void Start()
    {
        agent = GetComponent<UnityEngine.AI.NavMeshAgent>();
        
        agent.updateRotation = true;
        agent.updateUpAxis = true;

        ChoosePatrolPoint();
    }

    void Update()
    {
        float distance = Vector3.Distance(
            transform.position,
            player.position
        );

        if (distance < detectionRange)
        {
            chasing = true;
        }

        if (chasing)
        {
            agent.SetDestination(player.position);
        }
        else
        {
            if (!agent.pathPending &&
                agent.remainingDistance < 0.5f)
            {
                ChoosePatrolPoint();
            }
        }
    }

    void ChoosePatrolPoint()
    {
        int randomIndex = Random.Range(
            0, patrolPoints.Length
        );

            agent.SetDestination(
            patrolPoints[randomIndex].position
        );
    }
}

