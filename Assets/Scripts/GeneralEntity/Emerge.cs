using System;
using System.Collections;
using UnityEngine;

public class Emerge : MonoBehaviour
{
    [SerializeField] private Vector3 targetPosition;
    private Vector3 initialPosition;
    [SerializeField] private float emergeTime;
    public event Action OnFinish;


    private void Awake()
    {
        initialPosition = transform.localPosition;
    }

    private void Start()
    {
        
        StartCoroutine(LerpTransform());
    }


    IEnumerator LerpTransform()
    {
        float a = 0f;
        float aDelta = 1 / emergeTime; 
        while (a < 1)
        {
            a += aDelta * Time.deltaTime;
            transform.localPosition = Vector3.Lerp(initialPosition, targetPosition, Mathf.Sin(a * Mathf.PI/2));
            yield return new WaitForEndOfFrame();
        }

        OnFinish?.Invoke();
        
    }
}
