using System;
using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

public class PlayerScript : MonoBehaviour
{
    public float dmgcooldown = 0;
    public static PlayerScript instance;
    public InputActionAsset inputActions;
    private InputAction moveAction;
    private InputAction mousePosition;
    private InputAction castA;
    private InputAction castB;
    private InputAction castC;
    [SerializeField] private GameObject model;
    private Rigidbody rb;
    [Space]
    [SerializeField] private Transform cameraTarget;
    [SerializeField] private float cameraTargetDist;
    [SerializeField] private float cameraMoveSpeed;
    [Space]
    [SerializeField] private float maxSpeed;
    [SerializeField] private float accelTime;

    public event Action<int> cardPlayed;
    [NonSerialized] public Vector3 facing;
    [NonSerialized] public bool duplicating;

    [NonSerialized] public bool locked;
    private float initialDamp;

    private Health thisHealth;

    void Awake()
    {
        instance = this;
        moveAction = inputActions.FindAction("Run");
        mousePosition = inputActions.FindAction("MousePos");
        castA = inputActions.FindAction("SkillA");
        castB = inputActions.FindAction("SkillB");
        castC = inputActions.FindAction("SkillC");

        rb = GetComponent<Rigidbody>();
        initialDamp = rb.linearDamping;

        thisHealth = GetComponent<Health>();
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
            Vector3 moveDir = new Vector3(moveInput.x, 0f, moveInput.y);
            newCamPos = moveDir.normalized * cameraTargetDist;
        }
        Vector2 accelInput = moveInput.normalized * (maxSpeed / accelTime) * Time.deltaTime;
        rb.linearVelocity += new Vector3(accelInput.x, 0, accelInput.y);
        if (rb.linearVelocity.magnitude > maxSpeed) rb.linearVelocity = rb.linearVelocity.normalized * maxSpeed;

        Vector3 velocityRef = Vector3.zero;
        cameraTarget.localPosition = Vector3.SmoothDamp(cameraTarget.localPosition, newCamPos, ref velocityRef, 0.04f, cameraMoveSpeed);


        Vector3 newMousePos = mousePosition.ReadValue<Vector2>();
        //newMousePos = new Vector3(newMousePos.x, newMousePos.y, 100f);
        //newMousePos = Camera.main.ScreenToWorldPoint(newMousePos);
        //Debug.DrawRay(Camera.main.transform.position, newMousePos - Camera.main.transform.position, Color.cyan);    
        Ray mouseRay = Camera.main.ScreenPointToRay(newMousePos);
        Vector3 normalDir = mouseRay.direction.normalized;
        normalDir = normalDir * (1f / normalDir.y);
        Vector3 intersectionPoint =mouseRay.origin -  ((mouseRay.origin.y - 1.9f) * normalDir);
        Debug.DrawLine(Camera.main.transform.position, intersectionPoint, Color.hotPink);
        Debug.DrawLine(model.transform.position, intersectionPoint, Color.cyan);

        facing = intersectionPoint - transform.position;
        model.transform.forward = new Vector3(facing.x, model.transform.forward.y, facing.z);
        facing = new Vector3(facing.x, 0f, facing.z);

        if(dmgcooldown > 0)
        {
            dmgcooldown -= 1 * Time.deltaTime;
        }

        if (thisHealth.CurrentHealth <= 0)
            SceneManager.LoadScene("Gameover");
       


    }

    private void OnCollisionEnter(Collision collision)
    {
        if(collision.gameObject.layer == LayerMask.NameToLayer("Enemy"))
        {
            if(dmgcooldown <= 0)
            {
                gameObject.GetComponent<Health>().CurrentHealth -= 5;
                dmgcooldown = 2;
            }
        }    
    }

    private void OnCollisionStay(Collision collision)
    {
        if (collision.gameObject.layer == LayerMask.NameToLayer("Enemy"))
        {
            if (dmgcooldown <= 0)
            {
                gameObject.GetComponent<Health>().CurrentHealth -= 5;
                dmgcooldown = 2;
            }
        }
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
        rb.linearDamping = 13;
        locked = true;
        yield return new WaitForSeconds(lockTime);
        locked = false;
        rb.linearDamping = initialDamp;
    }

    public void HealPlayer(int value)
    {
        thisHealth.Heal(value);
    }
}


public enum PlayerVoid
{
    Duplicate
}