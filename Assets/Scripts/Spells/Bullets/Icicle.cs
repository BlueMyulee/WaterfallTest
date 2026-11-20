using System.Collections;
using UnityEngine;

public class Icicle : Bullet
{
    public override void Fire(Vector3 startPos, Vector3 direction)
    {
        hurtbox.enabled = true;
        transform.position = startPos;
        transform.LookAt(startPos + direction);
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
    }

}
