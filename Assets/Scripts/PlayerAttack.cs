using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(Damage))]
public class PlayerAttack : MonoBehaviour
{
    [Header("Input (from your InputActions asset)")]
    [SerializeField] private InputActionReference attackQ;
    [SerializeField] private InputActionReference attackW;
    [SerializeField] private InputActionReference attackE;

    [Header("Attack")]
    [SerializeField, Min(0.1f)] private float attackRadius = 3f;
    [SerializeField] private LayerMask targetLayers = ~0;

    [Tooltip("Optional. Uses the player position when unassigned.")]
    [SerializeField] private Transform attackOrigin;

    private Damage damage;
    private Health playerHealth;

    private readonly HashSet<Health> hitTargets = new HashSet<Health>();

    private Vector3 Center => attackOrigin != null ? attackOrigin.position : transform.position;

    private void Awake()
    {
        damage = GetComponent<Damage>();
        playerHealth = GetComponentInParent<Health>();
    }

    private void OnEnable()
    {
        attackQ.action.performed += OnAttackQ;
        attackW.action.performed += OnAttackW;
        attackE.action.performed += OnAttackE;

        attackQ.action.Enable();
        attackW.action.Enable();
        attackE.action.Enable();
    }

    private void OnDisable()
    {
        attackQ.action.performed -= OnAttackQ;
        attackW.action.performed -= OnAttackW;
        attackE.action.performed -= OnAttackE;

        attackQ.action.Disable();
        attackW.action.Disable();
        attackE.action.Disable();
    }

    // All three attacks call the same function.
    private void OnAttackQ(InputAction.CallbackContext context) => Attack();
    private void OnAttackW(InputAction.CallbackContext context) => Attack();
    private void OnAttackE(InputAction.CallbackContext context) => Attack();

    // Hit each target once, even if it has several colliders.
    private void Attack()
    {
        if (playerHealth.IsDead) return;

        hitTargets.Clear();

        Collider[] colliders = Physics.OverlapSphere(Center, attackRadius, targetLayers, QueryTriggerInteraction.Collide);

        foreach (Collider hit in colliders)
        {
            Health target = hit.GetComponentInParent<Health>();

            // Skip non-targets and the player. HashSet.Add is false if already hit.
            if (target == null || target == playerHealth || !hitTargets.Add(target))
                continue;

            damage.Attack(target);
        }
    }

    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(Center, attackRadius);
    }
}