using UnityEngine;

[RequireComponent(typeof(Rigidbody))]
public class GtaKeralaVehicle : MonoBehaviour
{
    [Header("Arcade driving")]
    [SerializeField] float acceleration = 17f;
    [SerializeField] float boostAcceleration = 23f;
    [SerializeField] float maxSpeed = 24f;
    [SerializeField] float steeringStrength = 82f;
    [SerializeField] float lateralGrip = 5.5f;
    [SerializeField] float brakeStrength = 2.5f;
    [Header("Seat and exit")]
    [SerializeField] Transform seatTransform;
    [SerializeField] Transform exitTransform;

    Rigidbody body;
    Vector2 driveInput;
    bool boostHeld;
    GtaKeralaPlayerController driver;

    public Transform SeatTransform => seatTransform ? seatTransform : transform;
    public Vector3 ExitPosition => exitTransform ? exitTransform.position : transform.position - transform.right * 2f + Vector3.up * 0.5f;

    void Awake()
    {
        body = GetComponent<Rigidbody>();
        body.mass = Mathf.Max(body.mass, 900f);
        body.interpolation = RigidbodyInterpolation.Interpolate;
        body.constraints |= RigidbodyConstraints.FreezeRotationX | RigidbodyConstraints.FreezeRotationZ;

        if (!seatTransform)
        {
            GameObject seat = new GameObject("Driver Seat");
            seat.transform.SetParent(transform, false);
            seat.transform.localPosition = new Vector3(0f, 0.85f, 0.1f);
            seatTransform = seat.transform;
        }
        if (!exitTransform)
        {
            GameObject exit = new GameObject("Exit Point");
            exit.transform.SetParent(transform, false);
            exit.transform.localPosition = new Vector3(-2f, 0.5f, 0f);
            exitTransform = exit.transform;
        }
    }

    void FixedUpdate()
    {
        if (!driver) return;

        float forwardSpeed = Vector3.Dot(body.velocity, transform.forward);
        float accelerationNow = boostHeld ? boostAcceleration : acceleration;
        if (Mathf.Abs(forwardSpeed) < maxSpeed || Mathf.Sign(driveInput.y) != Mathf.Sign(forwardSpeed))
            body.AddForce(transform.forward * (driveInput.y * accelerationNow), ForceMode.Acceleration);

        float steeringScale = Mathf.Clamp01(Mathf.Abs(forwardSpeed) / 3f);
        float directionSign = forwardSpeed >= 0f ? 1f : -1f;
        float yaw = driveInput.x * steeringStrength * steeringScale * directionSign * Time.fixedDeltaTime;
        body.MoveRotation(body.rotation * Quaternion.Euler(0f, yaw, 0f));

        Vector3 lateralVelocity = Vector3.Project(body.velocity, transform.right);
        body.AddForce(-lateralVelocity * lateralGrip, ForceMode.Acceleration);

        if (Mathf.Abs(driveInput.y) < 0.05f)
            body.AddForce(-transform.forward * forwardSpeed * brakeStrength * Time.fixedDeltaTime, ForceMode.Acceleration);

        body.AddForce(Vector3.down * Mathf.Abs(forwardSpeed) * 0.35f, ForceMode.Acceleration);
    }

    public void SetDriveInput(Vector2 input) => driveInput = Vector2.ClampMagnitude(input, 1f);
    public void SetBoostHeld(bool held) => boostHeld = held;
    public void SetDriver(GtaKeralaPlayerController player) => driver = player;

    public void ClearDriver()
    {
        driver = null;
        driveInput = Vector2.zero;
        boostHeld = false;
    }

#if UNITY_EDITOR
    void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.cyan;
        Gizmos.DrawWireSphere(transform.position, 3.2f);
        if (exitTransform) Gizmos.DrawSphere(exitTransform.position, 0.2f);
    }
#endif
}
