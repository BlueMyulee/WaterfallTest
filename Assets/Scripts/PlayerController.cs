using System;
using UnityEngine;
using UnityEngine.InputSystem;

//AUTHOR: Saturn25
//Player Singleton
[RequireComponent(typeof(Rigidbody))]
public class PlayerController : MonoBehaviour
{
    public static PlayerController instance;

    public InputActionAsset inputActions;
    private InputAction moveAction;
    private InputAction jumpAction;
    private InputAction skillA, skillB, skillC;
    private Rigidbody rb;
    private Collider hitbox;
    
    private bool jumpReady;

   
    [Header("Stats")]
    [SerializeField] private float accelTime;
    [SerializeField] private float moveSpeed;
    [SerializeField] private float jumpSpeed;

    public event Action<int> cardPlayed;

    void Awake()
    {
        instance = this;
        moveAction = inputActions.FindAction("Walk");
        jumpAction = inputActions.FindAction("Jump");
        skillA = inputActions.FindAction("SkillA");
        skillB = inputActions.FindAction("SkillB");
        skillC = inputActions.FindAction("SkillC");

        rb = GetComponent<Rigidbody>();
        hitbox = GetComponent<Collider>();
        accelTime = moveSpeed / accelTime;
    }

    private void Start()
    {
        jumpAction.performed += TryJump;
        skillA.performed += SkillA;
        skillB.performed += SkillB;
        skillC.performed += SkillC;
    }



    private void OnDestroy()
    {
        skillA.performed -= SkillA;
        skillB.performed -= SkillB;
        skillC.performed -= SkillC;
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

    private void SkillA(InputAction.CallbackContext context)
    {
        cardPlayed?.Invoke(0);
    }

    private void SkillB(InputAction.CallbackContext context)
    {
        cardPlayed?.Invoke(1);
    }

    private void SkillC(InputAction.CallbackContext context)
    {
        cardPlayed?.Invoke(2);
    }

    public void Bounce(float multiplier)
    {
        rb.AddForce(Vector3.up * jumpSpeed * multiplier, ForceMode.VelocityChange);
    }

    public float GetFacing()
    {
        return Mathf.Sign(rb.linearVelocity.x);
    }
}
