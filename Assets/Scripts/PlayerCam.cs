using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(Camera))]
public class PlayerCam : MonoBehaviour
{
    [Header("Input (from your InputActions asset)")]
    [SerializeField] private InputActionReference zoom;

    [Header("Player Transform")]
    [SerializeField] private Transform Player;
    [SerializeField] private Vector3 offset;

    [Header("Camera Angle & Distance")]
    [Range(0f, 90f)]
    [SerializeField] private float Angle = 30f;    // 90 for top down, 0 for side/front view
    [SerializeField] private float CamRot = 45f;
    [SerializeField] private float CamDist = 15f;
    [SerializeField] private float FOV = 35f;

    [Header("Damping")]
    [SerializeField] private float smoothTime = 0.25f;

    [Header("Camera Look Ahead")]
    [SerializeField] private bool useLookAhead = true;
    [SerializeField] private float lookAheadDistance = 1.5f;
    [SerializeField] private float lookAheadFullSpeed = 5f;
    [SerializeField] private float lookAheadSmoothTime = 0.4f;

    [Header("Zoom (mouse wheel)")]
    [SerializeField] private bool enableZoom = true;
    [SerializeField] private float zoomSpeed = 2f;
    [SerializeField] private float minZoom = 8f;
    [SerializeField] private float maxZoom = 22f;

    private Camera cam;
    private Vector3 smoothedFocus;
    private Vector3 focusVelocity;
    private Vector3 lastTargetPosition;
    private Vector3 lookAhead;
    private Vector3 lookAheadVelocity;

    private void Awake()
    {
        cam = GetComponent<Camera>();

        smoothedFocus = Player.position + offset;
        lastTargetPosition = Player.position;
    }

    private void OnEnable() => zoom.action.Enable();
    private void OnDisable() => zoom.action.Disable();

    private void LateUpdate()
    {
        // Health destroys the player on death
        if (Player == null) return;

        HandleZoom();
        UpdateLookAhead();

        Vector3 desiredFocus = Player.position + offset + lookAhead;
        smoothedFocus = Vector3.SmoothDamp(smoothedFocus, desiredFocus, ref focusVelocity, smoothTime);

        // Set every frame so FOV changes in the Inspector apply live.
        cam.fieldOfView = FOV;

        Quaternion rotation = Quaternion.Euler(Angle, CamRot, 0f);
        Vector3 position = smoothedFocus - rotation * Vector3.forward * CamDist;

        // World-space, so the parent's movement/rotation won't affect the camera.
        transform.SetPositionAndRotation(position, rotation);
    }

    private void UpdateLookAhead()
    {
        Vector3 desiredLookAhead = Vector3.zero;

        if (useLookAhead)
        {
            Vector3 velocity = (Player.position - lastTargetPosition) / Time.deltaTime;
            velocity.y = 0f; // ignore jumping/falling

            float speedFactor = Mathf.Clamp01(velocity.magnitude / lookAheadFullSpeed);
            desiredLookAhead = velocity.normalized * (lookAheadDistance * speedFactor);
        }

        lastTargetPosition = Player.position;
        lookAhead = Vector3.SmoothDamp(lookAhead, desiredLookAhead, ref lookAheadVelocity, lookAheadSmoothTime);
    }

    private void HandleZoom()
    {
        if (!enableZoom) return;

        float scroll = zoom.action.ReadValue<Vector2>().y;
        CamDist = Mathf.Clamp(CamDist - scroll * zoomSpeed, minZoom, maxZoom);
    }
}