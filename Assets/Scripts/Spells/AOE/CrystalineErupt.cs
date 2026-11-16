using Unity.VisualScripting;
using UnityEngine;

[RequireComponent(typeof(Emerge))]
public class CrystalineErupt : AOEBurst
{
    [SerializeField] private AudioClip clipSound;
    [SerializeField] private ParticleSystem particles;
    

    [Header("Shake Variables")]
    [SerializeField] private float despawnWarningTime;
    [SerializeField] private float shakeAmplitude;
    [SerializeField] private float shakeFrequency;

    private float timeAlive;
    private float functionTime;
    //private float lerpValue;

    private void Start()
    {
        //GetComponent<Emerge>().OnFinish += 
    }
    private void Update()
    {
        timeAlive += Time.deltaTime;

        if (timeAlive > lifetime - despawnWarningTime)
        {
            functionTime += Time.deltaTime;
            float lerpValue = shakeAmplitude * Mathf.Abs(((shakeFrequency * functionTime + 1) % 4) - 2) - shakeAmplitude;
            transform.localPosition = Vector3.LerpUnclamped(Vector3.zero, Vector3.right, lerpValue);
        }
    }

    private protected override void DespawnEffects()
    {
        particles.Play();
    }

    private void FinishMove()
    {
       
    }
}
