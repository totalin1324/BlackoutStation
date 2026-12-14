using UnityEngine;
using UnityEngine.AI;

// Skill 27: NavMesh patrol and chase
// Moves the drone with a NavMeshAgent. DroneFSM decides WHERE to go; this script only moves.
[RequireComponent(typeof(NavMeshAgent))]
public class DroneMovement : MonoBehaviour
{
    public Transform route;              // parent object; its children are the waypoints
    public Transform[] waypoints;        // patrol route, visited in order (filled from route)
    public float patrolSpeed = 2f;
    public float chaseSpeed = 4.5f;
    public float speedMultiplier = 1f;   // PowerManager raises this after power on

    NavMeshAgent agent;
    int currentWaypoint = 0;

    void Awake()
    {
        agent = GetComponent<NavMeshAgent>();

        // Read the waypoints from the route's children
        if (route != null)
        {
            waypoints = new Transform[route.childCount];
            for (int i = 0; i < route.childCount; i++)
                waypoints[i] = route.GetChild(i);
        }
    }

    // Follow the waypoints in a loop
    public void Patrol()
    {
        if (waypoints.Length == 0) return;
        agent.isStopped = false;
        agent.speed = patrolSpeed * speedMultiplier;
        agent.SetDestination(waypoints[currentWaypoint].position);

        if (!agent.pathPending && agent.remainingDistance < 0.5f)
            currentWaypoint = (currentWaypoint + 1) % waypoints.Length;
    }

    // Run toward a position (the player, or the last place the player was seen)
    public void MoveTo(Vector3 position, bool fast)
    {
        agent.isStopped = false;
        agent.speed = (fast ? chaseSpeed : patrolSpeed) * speedMultiplier;
        agent.SetDestination(position);
    }

    // Is there a full NavMesh path to this point? (false if the player is outside the drone's area)
    public bool CanReach(Vector3 position)
    {
        // 1. Find the NavMesh point under the target (the player stands ~1m above it)
        NavMeshHit hit;
        if (!NavMesh.SamplePosition(position, out hit, 2f, NavMesh.AllAreas)) return false;

        // 2. Is there a complete path from the drone to that point?
        NavMeshPath path = new NavMeshPath();
        return agent.CalculatePath(hit.position, path) && path.status == NavMeshPathStatus.PathComplete;
    }

    public bool Arrived()
    {
        return !agent.pathPending && agent.remainingDistance < 0.6f;
    }

    public void Stop()
    {
        agent.isStopped = true;
    }

    // Turn on the spot to face something (used while suspicious)
    public void FaceTowards(Vector3 position, float turnSpeed)
    {
        Vector3 dir = position - transform.position;
        dir.y = 0f;
        if (dir.sqrMagnitude < 0.01f) return;
        Quaternion target = Quaternion.LookRotation(dir);
        transform.rotation = Quaternion.Slerp(transform.rotation, target, turnSpeed * Time.deltaTime);
    }

    public void ResetRoute()
    {
        currentWaypoint = 0;
    }
}
