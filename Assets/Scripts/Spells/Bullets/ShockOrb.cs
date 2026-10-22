using System.Collections;
using UnityEngine;

public class ShockOrb : Bullet
{
    [SerializeField] private static ShockOrb lastOrb;
    [SerializeField] private float period;
    [SerializeField] private float maxDist;
    [SerializeField] private float pathThinness;

    [SerializeField] private float pathRotationDelta;

    [SerializeField] private float additionalOrbAngle;

    private float pathRotation;

    private TrailRenderer trail;
    private Vector3 oldPlayerPos;

    private void Awake()
    {
        trail = GetComponent<TrailRenderer>();
        trail.emitting = false;
        pathRotationDelta *= Mathf.Deg2Rad;
    }
    private void OnEnable()
    {
        trail.emitting = false;
        trail.Clear();
    }
    public override void Fire(Vector3 startPos, Vector3 direction)
    {
        trail.emitting = false;
        trail.Clear();
        transform.position = startPos;
        
        StartCoroutine(travel());
        oldPlayerPos = startPos;
    }

    private IEnumerator travel()
    {
        Vector3 newPlayerPos = PlayerScript.instance.transform.position;
        float functionAge = period/4f;
        float timeRatio = (Mathf.PI * 2) / period;
        trail.emitting = true;
        while (true)
        {
            
            if (functionAge >= period/4f) { functionAge -= period; pathRotation += pathRotationDelta; if (age > lifeTime) break; }
            float u = (functionAge * timeRatio);

            float xInitial = Mathf.Cos(u - Mathf.PI) * maxDist;
            float yInitial = Mathf.Cos(u - Mathf.PI) * Mathf.Sin(u - Mathf.PI) * pathThinness * maxDist;
            float xFinal = xInitial * Mathf.Cos(pathRotation) - yInitial * Mathf.Sin(pathRotation);
            float yFinal = xInitial * Mathf.Sin(pathRotation) + yInitial * Mathf.Cos(pathRotation);
            newPlayerPos = PlayerScript.instance.transform.position;
            transform.position = newPlayerPos + new Vector3(xFinal, 0.0f, yFinal);

            Vector3[] trailPoints = new Vector3[trail.positionCount];
            trail.GetPositions(trailPoints);
            for (int i = 0; i < trailPoints.Length; i++)
            {
                trailPoints[i] += (newPlayerPos - oldPlayerPos);
            }
            trail.SetPositions(trailPoints);
            oldPlayerPos = newPlayerPos;
            age += Time.deltaTime;
            functionAge += Time.deltaTime;
            yield return new WaitForEndOfFrame();
        }
        age = 0f;

        while (age < trail.time)
        {
            newPlayerPos = PlayerScript.instance.transform.position;
            transform.position = newPlayerPos;
            age += Time.deltaTime;
            Vector3[] trailPoints = new Vector3[trail.positionCount];
            trail.GetPositions(trailPoints);
            for (int i = 0; i < trailPoints.Length; i++)
            {
                trailPoints[i] += (newPlayerPos - oldPlayerPos);
            }
            trail.SetPositions(trailPoints);
            oldPlayerPos = newPlayerPos;

            yield return new WaitForEndOfFrame();
        }

        trail.Clear();
        trail.emitting = false;
        Despawn();
        
        yield break;
    }
}
