using UnityEngine;

[RequireComponent(typeof(Rigidbody))]
public class GtaKeralaTrafficAgent : MonoBehaviour
{
    [SerializeField] Transform[] route;
    [SerializeField] float cruiseSpeed = 8f;
    [SerializeField] float acceleration = 5f;
    [SerializeField] float turnSpeed = 3f;
    [SerializeField] float waypointRadius = 3f;

    Rigidbody body;
    int waypointIndex;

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
        if (route == null || route.Length == 0 || !route[waypointIndex]) return;

        Vector3 toTarget = route[waypointIndex].position - transform.position;
        toTarget.y = 0f;
        if (toTarget.magnitude <= waypointRadius)
        {
            waypointIndex = (waypointIndex + 1) % route.Length;
            return;
        }

        Vector3 desiredDirection = toTarget.normalized;
        Quaternion desiredRotation = Quaternion.LookRotation(desiredDirection, Vector3.up);
        body.MoveRotation(Quaternion.Slerp(body.rotation, desiredRotation, turnSpeed * Time.fixedDeltaTime));

        Vector3 desiredVelocity = desiredDirection * cruiseSpeed;
        Vector3 currentVelocity = Vector3.ProjectOnPlane(body.velocity, Vector3.up);
        Vector3 velocityChange = desiredVelocity - currentVelocity;
        body.AddForce(Vector3.ClampMagnitude(velocityChange, acceleration), ForceMode.Acceleration);
    }
}
