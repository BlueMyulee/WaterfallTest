using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(Damage))]
public class PlayerAttack : MonoBehaviour
{
    [Header("Attack")]
    [SerializeField, Min(0.1f)] private float attackRadius = 3f;
    [SerializeField, Min(0f)] private float attackCooldown = 0.5f;
    [SerializeField] private LayerMask targetLayers = ~0;

    [Tooltip("Optional. Uses the player position when unassigned.")]
    [SerializeField] private Transform attackOrigin;

    private Damage damage;
    private Health playerHealth;
    private InputAction attackAction;
    private float attackTime;

    private readonly HashSet<Health> hitTargets = new HashSet<Health>();

    private void Awake()
    {
        damage = GetComponent<Damage>();
        playerHealth = GetComponentInParent<Health>();

        attackAction = new InputAction(
            "Attack",
            InputActionType.Button,
            "<Keyboard>/e");
    }

    private void OnEnable()
    {
        attackAction.Enable();
    }

    private void OnDisable()
    {
        attackAction.Disable();
    }

    private void OnDestroy()
    {
        attackAction?.Dispose();
    }

    private void Update()
    {
        if (playerHealth != null && playerHealth.IsDead)
            return;

        if (attackAction.WasPressedThisFrame()
            && Time.time >= attackTime)
        {
            Attack();
            attackTime = Time.time + attackCooldown;
        }
    }

    // Hit each target once, even if it has several colliders.
    private void Attack()
    {
        Vector3 center = transform.position;

        if (attackOrigin != null)
            center = attackOrigin.position;

        Collider[] colliders = Physics.OverlapSphere(
            center,
            attackRadius,
            targetLayers,
            QueryTriggerInteraction.Collide);

        hitTargets.Clear();

        foreach (Collider hit in colliders)
        {
            Health target = hit.GetComponentInParent<Health>();

            if (target == null)
                continue;

            if (target == playerHealth
                || target.transform == transform
                || target.transform.IsChildOf(transform))
            {
                continue;
            }

            if (hitTargets.Contains(target))
                continue;

            hitTargets.Add(target);
            damage.Attack(target);
        }
    }

    private void OnDrawGizmosSelected()
    {
        Vector3 center = transform.position;

        if (attackOrigin != null)
            center = attackOrigin.position;

        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(center, attackRadius);
    }
}
