using UnityEngine;

[RequireComponent(typeof(CharacterController))]
public class GtaKeralaPlayerController : MonoBehaviour
{
    [SerializeField] float moveSpeed = 5f;
    [SerializeField] float runMultiplier = 1.6f;
    [SerializeField] float gravity = -20f;
    [SerializeField] Transform cameraTransform;

    CharacterController controller;
    Vector2 moveInput;
    float verticalVelocity;
    bool runHeld;

    void Awake()
    {
        controller = GetComponent<CharacterController>();
        if (cameraTransform == null && Camera.main != null)
            cameraTransform = Camera.main.transform;
    }

    void Update()
    {
#if UNITY_EDITOR || UNITY_STANDALONE
        Vector2 keyboard = new Vector2(Input.GetAxisRaw("Horizontal"), Input.GetAxisRaw("Vertical"));
        if (keyboard.sqrMagnitude > 0.01f) moveInput = Vector2.ClampMagnitude(keyboard, 1f);
        else if (moveInput == Vector2.zero) moveInput = Vector2.zero;
        bool keyboardRun = Input.GetKey(KeyCode.LeftShift);
#else
        bool keyboardRun = false;
#endif
        Vector3 forward = cameraTransform ? Vector3.ProjectOnPlane(cameraTransform.forward, Vector3.up).normalized : Vector3.forward;
        Vector3 right = cameraTransform ? Vector3.ProjectOnPlane(cameraTransform.right, Vector3.up).normalized : Vector3.right;
        Vector3 direction = Vector3.ClampMagnitude(forward * moveInput.y + right * moveInput.x, 1f);
        float speed = moveSpeed * ((runHeld || keyboardRun) ? runMultiplier : 1f);

        if (controller.isGrounded && verticalVelocity < 0f) verticalVelocity = -2f;
        verticalVelocity += gravity * Time.deltaTime;
        Vector3 velocity = direction * speed;
        velocity.y = verticalVelocity;
        controller.Move(velocity * Time.deltaTime);

        if (direction.sqrMagnitude > 0.01f)
            transform.rotation = Quaternion.Slerp(transform.rotation, Quaternion.LookRotation(direction), 12f * Time.deltaTime);
    }

    public void SetMoveInput(Vector2 value) => moveInput = Vector2.ClampMagnitude(value, 1f);
    public void SetRunHeld(bool value) => runHeld = value;
    public void RequestJump(float jumpHeight = 1.2f)
    {
        if (controller.isGrounded) verticalVelocity = Mathf.Sqrt(jumpHeight * -2f * gravity);
    }
}
