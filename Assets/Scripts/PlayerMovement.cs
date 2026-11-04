using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(CharacterController))]
public class PlayerMovement : MonoBehaviour
{
    [Header("Input")]
    [SerializeField] private InputActionReference move;
    [SerializeField] private InputActionReference jump;
    [SerializeField] private InputActionReference dash;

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

    private float fallSpeed;
    private float dashTimer;
    private float cooldown;
    private Vector3 dashDirection;

    private void Awake()
    {
        controller = GetComponent<CharacterController>();
    }

    private void OnEnable()
    {
        move.action.Enable();
        jump.action.Enable();
        dash.action.Enable();
    }

    private void OnDisable()
    {
        move.action.Disable();
        jump.action.Disable();
        dash.action.Disable();
    }

    private void Update()
    {
        float deltaTime = Time.deltaTime;

        cooldown = Mathf.Max(0f, cooldown - deltaTime);

        CheckGround();

        if (IsGrounded)
            fallSpeed = -2f;

        Vector2 input = Vector2.ClampMagnitude(move.action.ReadValue<Vector2>(), 1f);
        Vector3 moveDirection = GetDirection(input);

        if (jump.action.WasPressedThisFrame() && IsGrounded)
            fallSpeed = Mathf.Sqrt(2f * gravity * jumpHeight);

        if (dash.action.WasPressedThisFrame() && !IsDashing && cooldown <= 0f && (IsGrounded || allowAirDash))
        {
            dashDirection = moveDirection.sqrMagnitude > 0.001f? moveDirection.normalized: GetDirection(Vector2.up).normalized;

            dashTimer = dashDuration;
            cooldown = dashDuration + dashCooldown;
        }

        // Split the frame so a dash that ends mid-frame doesn't overshoot.
        float dashStep = Mathf.Min(dashTimer, deltaTime);
        float normalStep = deltaTime - dashStep;
        dashTimer -= dashStep;

        fallSpeed = Mathf.Max(fallSpeed - gravity * deltaTime, -terminalFallSpeed);

        Vector3 displacement =
            dashDirection * dashSpeed * dashStep
            + moveDirection * moveSpeed * normalStep
            + Vector3.up * fallSpeed * deltaTime;

        CollisionFlags collisions = controller.Move(displacement);

        if ((collisions & CollisionFlags.Above) != 0 && fallSpeed > 0f) {fallSpeed = 0f;}
    }

    // Keeps camera-relative movement flat
    private Vector3 GetDirection(Vector2 input)
    {
        Vector3 forward = Vector3.ProjectOnPlane(cameraTransform.forward, Vector3.up);

        // Top-down camera looks straight down, so use its up axis instead.
        if (forward.sqrMagnitude < 0.001f)
            forward = Vector3.ProjectOnPlane(cameraTransform.up, Vector3.up);

        forward.Normalize();
        Vector3 right = Vector3.Cross(Vector3.up, forward);

        return forward * input.y + right * input.x;
    }

    private void CheckGround()
    {
        Bounds bounds = controller.bounds;

        Vector3 origin = new Vector3(bounds.center.x, bounds.min.y + rayStartHeight, bounds.center.z);
        float rayLength = rayStartHeight + groundCheckDistance;

        bool hitGround = Physics.Raycast(origin, Vector3.down, out RaycastHit hit, rayLength,
            groundMask, QueryTriggerInteraction.Ignore);
        IsGrounded = fallSpeed <= 0f && hitGround && Vector3.Angle(hit.normal, Vector3.up) <= controller.slopeLimit;
    }
}