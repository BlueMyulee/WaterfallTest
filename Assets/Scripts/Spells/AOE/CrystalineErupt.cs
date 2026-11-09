using Unity.VisualScripting;
using UnityEngine;

public class CrystalineErupt : AOEBurst
{
    [SerializeField] private ParticleSystem particles;
    private protected override void DespawnEffects()
    {
        particles.Play();
    }
}
