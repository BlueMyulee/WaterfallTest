using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(CharacterController))]
public class PlayerMovement : MonoBehaviour
{
    [Header("Movement")]
    [SerializeField] private Transform cameraTransform;
    [SerializeField, Min(0f)] private float moveSpeed = 6f;

    [Header("Jump and Gravity")]
    [SerializeField, Min(0f)] private float jumpHeight = 2f;
    [SerializeField, Min(0.1f)] private float gravity = 25f;
    [SerializeField, Min(1f)] private float terminalFallSpeed = 50f;

    [Header("Ground Raycast")]
    [SerializeField] private LayerMask groundMask;
    [SerializeField, Min(0.01f)] private float groundCheckDistance = 0.15f;
    [SerializeField, Min(0.01f)] private float rayStartHeight = 0.2f;

    [Header("Dash")]
    [SerializeField, Min(0f)] private float dashSpeed = 18f;
    [SerializeField, Min(0.01f)] private float dashDuration = 0.2f;
    [SerializeField, Min(0f)] private float dashCooldown = 0.8f;
    [SerializeField] private bool allowAirDash = true;

    public bool IsGrounded { get; private set; }
    public bool IsDashing => dashTimer > 0f;

    private CharacterController controller;

    private InputAction moveAction;
    private InputAction jumpAction;
    private InputAction dashAction;

    private float fallSpeed;
    private float dashTimer;
    private float cooldown;

    private Vector3 dashDirection;

    private void Awake()
    {
        controller = GetComponent<CharacterController>();

        if (cameraTransform == null && Camera.main != null)
            cameraTransform = Camera.main.transform;

        moveAction = new InputAction("Move", InputActionType.Value);

        moveAction.AddCompositeBinding("2DVector")
            .With("Up", "<Keyboard>/w")
            .With("Down", "<Keyboard>/s")
            .With("Left", "<Keyboard>/a")
            .With("Right", "<Keyboard>/d");

        moveAction.AddBinding("<Gamepad>/leftStick");

        jumpAction = new InputAction("Jump", InputActionType.Button);

        jumpAction.AddBinding("<Keyboard>/space");
        jumpAction.AddBinding("<Gamepad>/buttonSouth");

        dashAction = new InputAction("Dash", InputActionType.Button);

        dashAction.AddBinding("<Keyboard>/leftShift");
        dashAction.AddBinding("<Gamepad>/buttonEast");
    }

    private void OnEnable()
    {
        moveAction.Enable();
        jumpAction.Enable();
        dashAction.Enable();
    }

    private void OnDisable()
    {
        moveAction.Disable();
        jumpAction.Disable();
        dashAction.Disable();

        fallSpeed = 0f;
        dashTimer = 0f;
        cooldown = 0f;
        IsGrounded = false;
    }

    private void OnDestroy()
    {
        moveAction?.Dispose();
        jumpAction?.Dispose();
        dashAction?.Dispose();
    }

    private void Update()
    {
        if (!controller.enabled)
            return;

        float deltaTime = Time.deltaTime;

        if (deltaTime <= 0f)
            return;

        cooldown = Mathf.Max(0f, cooldown - deltaTime);

        CheckGround();

        if (IsGrounded && fallSpeed < 0f)
            fallSpeed = -2f;

        Vector2 input = Vector2.ClampMagnitude(moveAction.ReadValue<Vector2>(), 1f);

        Vector3 moveDirection = GetDirection(input);

        if (jumpAction.WasPressedThisFrame() && IsGrounded)
        {
            fallSpeed = Mathf.Sqrt(2f * gravity * jumpHeight);

            IsGrounded = false;
        }

        if (dashAction.WasPressedThisFrame()
            && !IsDashing
            && cooldown <= 0f
            && (IsGrounded || allowAirDash))
        {
            dashDirection = GetDirection(Vector2.up).normalized;

            if (moveDirection.sqrMagnitude > 0.001f)
                dashDirection = moveDirection.normalized;

            dashTimer = dashDuration;

            cooldown = dashDuration + dashCooldown;
        }

        float dashStep = Mathf.Min(dashTimer, deltaTime);
        float normalStep = deltaTime - dashStep;

        Vector3 displacement =
            dashDirection * dashSpeed * dashStep
            + moveDirection * moveSpeed * normalStep;

        dashTimer = Mathf.Max(0f, dashTimer - deltaTime);

        fallSpeed = Mathf.Max(
            fallSpeed - gravity * deltaTime,
            -terminalFallSpeed);

        displacement += Vector3.up * fallSpeed * deltaTime;

        CollisionFlags collisions = controller.Move(displacement);

        if ((collisions & CollisionFlags.Above) != 0
            && fallSpeed > 0f)
        {
            fallSpeed = 0f;
        }

        CheckGround();

        if (IsGrounded && fallSpeed < 0f)
            fallSpeed = -2f;
    }

    // Keep camera-relative movement flat, including with a top-down camera.
    private Vector3 GetDirection(Vector2 input)
    {
        Transform reference = transform;

        if (cameraTransform != null)
            reference = cameraTransform;

        Vector3 forward = Vector3.ProjectOnPlane(reference.forward, Vector3.up);

        if (forward.sqrMagnitude < 0.001f)
        {
            forward = Vector3.ProjectOnPlane(reference.up, Vector3.up);
        }

        forward.Normalize();

        Vector3 right = Vector3.Cross(Vector3.up, forward);

        return forward * input.y + right * input.x;
    }

    private void CheckGround()
    {
        Bounds bounds = controller.bounds;

        Vector3 origin = new Vector3(
            bounds.center.x,
            bounds.min.y + rayStartHeight,
            bounds.center.z);

        float rayLength = rayStartHeight + groundCheckDistance;

        bool hitGround = Physics.Raycast(
            origin,
            Vector3.down,
            out RaycastHit hit,
            rayLength,
            groundMask,
            QueryTriggerInteraction.Ignore);

        IsGrounded =
            fallSpeed <= 0f
            && hitGround
            && Vector3.Angle(hit.normal, Vector3.up)
                <= controller.slopeLimit;

        Debug.DrawRay(
            origin,
            Vector3.down * rayLength,
            IsGrounded ? Color.green : Color.red);
    }
}
