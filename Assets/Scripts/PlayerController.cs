using System;
using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(Rigidbody))]
public class PlayerController : MonoBehaviour
{
    public InputActionAsset inputActions;
    private InputAction moveAction;
    private InputAction jumpAction;
    private Rigidbody rb;
    private Collider hitbox;

    private bool jumpReady;

    [Header("Stats")]
    [SerializeField] private float accelTime;
    [SerializeField] private float moveSpeed;
    [SerializeField] private float jumpSpeed;

    void Awake()
    {
        moveAction = inputActions.FindAction("Walk");
        jumpAction = inputActions.FindAction("Jump");

        rb = GetComponent<Rigidbody>();
        hitbox = GetComponent<Collider>();
        accelTime = moveSpeed / accelTime;
    }

    private void Start()
    {
        jumpAction.performed += TryJump;
    }



    private void OnDestroy()
    {
        jumpAction.performed -= TryJump;
    }

    void Update()
    {
        float moveInput = moveAction.ReadValue<float>();
        float newSpeed = rb.linearVelocity.x + moveInput * accelTime * Time.deltaTime;
        if (moveInput < 0) newSpeed = Mathf.Max(newSpeed, -moveSpeed);
        else if (moveInput > 0) newSpeed = Mathf.Min(newSpeed, moveSpeed);
        rb.linearVelocity = new Vector3(newSpeed, rb.linearVelocity.y);
    }

    private void TryJump(InputAction.CallbackContext context)
    {
        if (jumpReady)
        {
            rb.AddForce(Vector3.up * jumpSpeed, ForceMode.VelocityChange);
            jumpReady = false;
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        jumpReady = true;
    }
    private void OnTriggerExit(Collider other)
    {
        jumpReady = false;
    }

}
