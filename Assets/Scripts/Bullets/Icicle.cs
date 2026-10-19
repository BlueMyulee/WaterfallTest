using System.Collections;
using UnityEngine;

public class Icicle : Bullet
{
    public override void Fire(Vector3 startPos, Vector3 direction)
    {
        transform.position = startPos;
        float angle = Mathf.Atan2(direction.z, direction.x) * Mathf.Rad2Deg;

        transform.LookAt(transform.position + direction);
        StartCoroutine(travel(direction.normalized));
    }

    private IEnumerator travel(Vector3 direction)
    {
        while (age < lifeTime)
        {
            age += Time.deltaTime;
            transform.position += direction * Time.deltaTime * projSpeed;
            yield return new WaitForEndOfFrame();
        }
        Despawn();
        yield break;
    }
}
