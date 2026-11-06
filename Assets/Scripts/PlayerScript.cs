using System;
using System.Collections;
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
    [SerializeField] private float cameraMoveSpeed;
    [Space]
    [SerializeField] private float maxSpeed;
    [SerializeField] private float accelTime;

    public event Action<int> cardPlayed;
    public Vector3 facing;
    public bool duplicating;

    public bool locked;
    private float initialDamp;

    void Awake()
    {
        instance = this;
        moveAction = inputActions.FindAction("Run");
        castA = inputActions.FindAction("SkillA");
        castB = inputActions.FindAction("SkillB");
        castC = inputActions.FindAction("SkillC");

        rb = GetComponent<Rigidbody>();
        initialDamp = rb.linearDamping;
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


        if (locked) return;
        Vector2 moveInput = moveAction.ReadValue<Vector2>();
        Vector3 newCamPos = Vector3.zero;
        if (moveInput != Vector2.zero)
        {
            facing = new Vector3(moveInput.x, 0f, moveInput.y);
            newCamPos = facing.normalized * cameraTargetDist;
        }
        Vector2 accelInput = moveInput.normalized * (maxSpeed / accelTime) * Time.deltaTime;
        rb.linearVelocity += new Vector3(accelInput.x, 0, accelInput.y);
        if (rb.linearVelocity.magnitude > maxSpeed) rb.linearVelocity = rb.linearVelocity.normalized * maxSpeed;

        //cameraTarget.localPosition = Vector3.MoveTowards(cameraTarget.localPosition, newCamPos, cameraMoveSpeed * Time.deltaTime);
        Vector3 velocityRef = Vector3.zero;
        cameraTarget.localPosition = Vector3.SmoothDamp(cameraTarget.localPosition, newCamPos, ref velocityRef, 0.04f, cameraMoveSpeed);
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

    public void ChannelLock(float channelTime)
    {
        StartCoroutine(LockSelf(channelTime));
    }

    IEnumerator LockSelf(float lockTime)
    {
        rb.linearDamping = 15;
        locked = true;
        yield return new WaitForSeconds(lockTime);
        locked = false;
        rb.linearDamping = initialDamp;
    }
}


public enum PlayerVoid
{
    Duplicate
}