using System.Collections;
using UnityEngine;

public class BloodTap : Icicle
{
    [SerializeField] private LineRenderer tether;
    [SerializeField] private GameObject mesh;
    [SerializeField] private float tetherMaxRange;
    [SerializeField] private float healRatio;
    [SerializeField] private float tetherTravelTime;

    private float lastTetherDirection;


    private protected override void HitEffects(Health opponentHealth)
    {
        
        mesh.SetActive(false);
        hurtbox.enabled = false;
        StopAllCoroutines();
        StartCoroutine(TetherEnemy(opponentHealth));
    }
    private IEnumerator TetherEnemy(Health enemyHealth)
    {
        
        age = 0;
        tether.enabled = true;
        int lineMidpoint = tether.positionCount / 2;
        int pulsesLeft = (int)(lifeTime / tetherTravelTime);
        float damagePerPulse = damage / pulsesLeft * 2;        
        float oldPingPong = Mathf.PingPong(age * tetherTravelTime + 1, 1);
        lastTetherDirection = -1;
        while (pulsesLeft > 0 && enemyHealth.CurrentHealth > 0f)
        {
            age += Time.deltaTime;
            float newPingPong = Mathf.PingPong(age * tetherTravelTime + 1, 1);
            tether.SetPosition(0, PlayerScript.instance.transform.position);
            tether.SetPosition(lineMidpoint, Vector3.Lerp(tether.GetPosition(0), tether.GetPosition(tether.positionCount-1), newPingPong));  
            tether.SetPosition(tether.positionCount-1 ,enemyHealth.transform.position);

            for (int i = 1; i < lineMidpoint; i++)
            {
                tether.SetPosition(i, Vector3.Lerp(tether.GetPosition(0), tether.GetPosition(lineMidpoint), i/lineMidpoint));
            }

            for (int i = lineMidpoint+1; i < tether.positionCount-1; i++)
            {
                tether.SetPosition(i, Vector3.Lerp(tether.GetPosition(lineMidpoint), tether.GetPosition(tether.positionCount-1), i/tether.positionCount-1));
            }

            tether.widthMultiplier = Mathf.Lerp(0.25f, 1f, 1 - Vector3.Distance(tether.GetPosition(0), tether.GetPosition(tether.positionCount -1)) / tetherMaxRange);

            if (Mathf.Sign(newPingPong - oldPingPong) != Mathf.Sign(lastTetherDirection))
            {
                if (Mathf.Sign(lastTetherDirection) == -1)
                {
                    PlayerScript.instance.HealPlayer((int)(damagePerPulse * healRatio));
                } else
                {
                    
                    enemyHealth.TakeDamage((int)damagePerPulse);
                    
                }
                lastTetherDirection = Mathf.Sign(newPingPong - oldPingPong);
                pulsesLeft--;
            }

            oldPingPong = newPingPong;

            yield return new WaitForEndOfFrame();
        }

        Despawn();
        
    }

    private protected override void Despawn()
    {
        base.Despawn();
        tether.enabled = false;
        mesh.SetActive(true);
    }
}
