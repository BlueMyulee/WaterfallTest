using System.Collections;
using Unity.VisualScripting;
using UnityEngine;

public class Icicle : Bullet
{
    public override void Fire(Vector3 startPos, Vector3 direction)
    {
        transform.position = startPos;
        float angle = Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg;

        transform.Rotate(0f, 0f, angle + 90f);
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
