
using UnityEngine;

public class PeonAI : Enemy
{
    private enum PeonState
    {
        Idle,
        Chase,
        Attack
    }

    [Header("Enemy Settings")]
    [SerializeField] private float detectionRange = 15f;
    [SerializeField] private float attackRange = 2f;
    private PeonState currentState;
    
    public override void Spawn()
    {
        base.Spawn();
        currentState = PeonState.Idle;
    }
    private void Update()
    {
        switch (currentState)
        {
            case PeonState.Idle:
                Idle();
                break;

            case PeonState.Chase:
                Chase();
                break;

            case PeonState.Attack:
                Attack();
                break;
        }
    }


    private void Chase()
    {
        Vector3 targetPosition = PlayerScript.instance.transform.position;
        Vector3 dir = (targetPosition- transform.position).normalized;
        rb.linearVelocity = new Vector3(dir.x, 0f, dir.z);

    }

    private void Attack()
    {
        // Attack logic
    }
    private void Idle()
    {
        if (Vector3.Distance(transform.position, PlayerScript.instance.transform.position) < detectionRange)
        {
            currentState = PeonState.Chase;
        }
    }

}
