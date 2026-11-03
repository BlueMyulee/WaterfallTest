using System;
using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerScript : MonoBehaviour
{
    public static PlayerScript instance;
    public InputActionAsset inputActions;
    private InputAction moveAction;
    private InputAction castA;
    private InputAction castB;
    private InputAction castC;

    private Rigidbody rb;
    [Space]
    [SerializeField] private Transform cameraTarget;
    [SerializeField] private float cameraTargetDist;
    [Space]
    [SerializeField] private float maxSpeed;
    [SerializeField] private float accelTime;

    public event Action<int> cardPlayed;
    public Vector3 facing;
    public bool duplicating;

    void Awake()
    {
        instance = this;
        moveAction = inputActions.FindAction("Run");
        castA = inputActions.FindAction("SkillA");
        castB = inputActions.FindAction("SkillB");
        castC = inputActions.FindAction("SkillC");

        rb = GetComponent<Rigidbody>();
        //rb.maxLinearVelocity = maxSpeed;
    }

    private void OnEnable()
    {
        castA.performed += SkillA;
        castB.performed += SkillB;
        castC.performed += SkillC;
    }



    private void OnDestroy()
    {
        castA.performed -= SkillA;
        castB.performed -= SkillB;
        castC.performed -= SkillC;
    }




    // Update is called once per frame
    void Update()
    {
        Vector2 moveInput = moveAction.ReadValue<Vector2>();
        if (moveInput != Vector2.zero)
        {
            facing = new Vector3(moveInput.x, 0f, moveInput.y);
        }
        Vector2 accelInput = moveInput.normalized * (maxSpeed / accelTime) * Time.deltaTime;
        rb.linearVelocity += new Vector3(accelInput.x, 0, accelInput.y);
        if (rb.linearVelocity.magnitude > maxSpeed) rb.linearVelocity = rb.linearVelocity.normalized * maxSpeed;
        

        Vector3 newCamPos = rb.linearVelocity.normalized * cameraTargetDist * (rb.linearVelocity.magnitude / maxSpeed);
        cameraTarget.localPosition = newCamPos;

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

}

public enum PlayerVoid
{
    Duplicate
}