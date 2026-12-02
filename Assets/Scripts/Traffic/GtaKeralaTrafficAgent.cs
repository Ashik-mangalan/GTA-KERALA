using UnityEngine;

[RequireComponent(typeof(Rigidbody))]
public class GtaKeralaTrafficAgent : MonoBehaviour
{
    [Header("Route")]
    [SerializeField] Transform[] route;
    [SerializeField, Min(1f)] float cruiseSpeed = 8f;
    [SerializeField, Min(0.1f)] float acceleration = 5f;
    [SerializeField, Min(0.1f)] float braking = 10f;
    [SerializeField, Min(0.1f)] float turnSpeed = 3f;
    [SerializeField, Min(0.5f)] float waypointRadius = 3f;

    [Header("Basic obstacle awareness")]
    [SerializeField, Min(0.1f)] float detectionDistance = 8f;
    [SerializeField, Min(0.1f)] float detectionRadius = 0.7f;
    [SerializeField] LayerMask obstacleMask = ~0;

    Rigidbody body;
    int waypointIndex;
    readonly RaycastHit[] obstacleHits = new RaycastHit[8];

    public void SetRoute(Transform[] points)
    {
        route = points;
        waypointIndex = 0;
    }

    void Awake()
    {
        body = GetComponent<Rigidbody>();
        body.interpolation = RigidbodyInterpolation.Interpolate;
        body.constraints |= RigidbodyConstraints.FreezeRotationX | RigidbodyConstraints.FreezeRotationZ;
    }

    void FixedUpdate()
    {
        if (route == null || route.Length == 0) return;
        if (waypointIndex >= route.Length) waypointIndex = 0;
        Transform target = route[waypointIndex];
        if (!target)
        {
            waypointIndex = (waypointIndex + 1) % route.Length;
            return;
        }

        Vector3 toTarget = target.position - transform.position;
        toTarget.y = 0f;
        if (toTarget.magnitude <= waypointRadius)
        {
            waypointIndex = (waypointIndex + 1) % route.Length;
            return;
        }

        Vector3 desiredDirection = toTarget.normalized;
        Quaternion desiredRotation = Quaternion.LookRotation(desiredDirection, Vector3.up);
        body.MoveRotation(Quaternion.Slerp(body.rotation, desiredRotation, turnSpeed * Time.fixedDeltaTime));

        bool blocked = IsPathBlocked();
        float targetSpeed = blocked ? 0f : cruiseSpeed;
        Vector3 desiredVelocity = desiredDirection * targetSpeed;
        Vector3 currentVelocity = Vector3.ProjectOnPlane(body.velocity, Vector3.up);
        Vector3 velocityChange = desiredVelocity - currentVelocity;
        float response = blocked ? braking : acceleration;
        body.AddForce(Vector3.ClampMagnitude(velocityChange, response * Time.fixedDeltaTime),
            ForceMode.VelocityChange);
    }

    bool IsPathBlocked()
    {
        Vector3 origin = transform.position + transform.forward * 2.1f + Vector3.up * 0.65f;
        int hitCount = Physics.SphereCastNonAlloc(origin, detectionRadius, transform.forward,
            obstacleHits, detectionDistance, obstacleMask, QueryTriggerInteraction.Ignore);

        for (int i = 0; i < hitCount; i++)
        {
            Collider hitCollider = obstacleHits[i].collider;
            if (!hitCollider || hitCollider.transform.root == transform.root) continue;
            // Ignore decorative waypoint objects and non-solid triggers.
            if (hitCollider.GetComponentInParent<GtaKeralaTrafficAgent>() == this) continue;
            return true;
        }
        return false;
    }
}
