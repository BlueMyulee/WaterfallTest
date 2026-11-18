using System.Collections;
using Unity.VisualScripting;
using UnityEngine;

public class AOEBurst : MonoBehaviour
{
    [SerializeField] private protected float lifetime;
    [SerializeField] private float damage;

    private void OnEnable()
    {
        StartCoroutine(countdownLife());
    }

    private protected virtual void OnTriggerEnter(Collider other)
    {
        Debug.Log("GOTCHA: " + Time.time);
        Health enemyHealth = other.gameObject.GetComponent<Health>();
        if (enemyHealth == null) return;
        AdditionalEffects(enemyHealth);
        enemyHealth.TakeDamage((int)damage);
    }

    private protected virtual void AdditionalEffects(Health enemyHealth)
    {

    }
    private protected virtual void DespawnEffects()
    {

    }

    private IEnumerator countdownLife()
    {
        yield return new WaitForSeconds(lifetime);
        DespawnEffects();
        Destroy(gameObject);
    }
}
