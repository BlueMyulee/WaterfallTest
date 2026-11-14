using UnityEngine;

public class CrystalDmg : MonoBehaviour
{
    private void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.CompareTag("Enemy1") || collision.gameObject.CompareTag("Enemy2"))
        {
            collision.gameObject.GetComponent<Health>().Die();
        }
    }
}
