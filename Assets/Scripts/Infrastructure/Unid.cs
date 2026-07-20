using UnityEngine;
using UnityEngine.AI;

[RequireComponent(typeof(NavMeshAgent))]
public abstract class Unid : MonoBehaviour, IMovable
{
    [SerializeField] protected UnidStats stats;

    protected NavMeshAgent agent;

    protected virtual void Awake()
    {
        agent = GetComponent<NavMeshAgent>();
        agent.speed = stats.speed;
    }

    public bool HasArrived =>
        !agent.pathPending && agent.remainingDistance <= agent.stoppingDistance;

    public void MoveTo(Vector3 destination) =>
        agent.SetDestination(destination);
}