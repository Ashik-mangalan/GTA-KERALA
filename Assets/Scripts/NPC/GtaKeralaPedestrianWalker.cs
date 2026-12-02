using UnityEngine;

public class GtaKeralaPedestrianWalker : MonoBehaviour
{
    [SerializeField] Transform[] waypoints;
    [SerializeField] float walkSpeed = 1.25f;
    [SerializeField] float turnSpeed = 5f;
    [SerializeField] float waypointRadius = 0.7f;
    [SerializeField] float pauseAtWaypoint = 1.2f;

    int waypointIndex;
    float pauseTimer;

    public void SetWaypoints(Transform[] points)
    {
        waypoints = points;
        waypointIndex = 0;
        pauseTimer = 0f;
    }

    void Update()
    {
        if (waypoints == null || waypoints.Length == 0) return;
        if (!waypoints[waypointIndex])
        {
            AdvanceWaypoint();
            return;
        }

        Vector3 target = waypoints[waypointIndex].position;
        Vector3 direction = target - transform.position;
        direction.y = 0f;

        if (direction.magnitude <= waypointRadius)
        {
            pauseTimer += Time.deltaTime;
            if (pauseTimer >= pauseAtWaypoint) AdvanceWaypoint();
            return;
        }

        pauseTimer = 0f;
        Vector3 heading = direction.normalized;
        transform.position += heading * walkSpeed * Time.deltaTime;
        if (heading.sqrMagnitude > 0.001f)
            transform.rotation = Quaternion.Slerp(transform.rotation, Quaternion.LookRotation(heading), turnSpeed * Time.deltaTime);
    }

    void AdvanceWaypoint()
    {
        waypointIndex = (waypointIndex + 1) % waypoints.Length;
        pauseTimer = 0f;
    }
}
