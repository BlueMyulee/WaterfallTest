using System.Collections;
using UnityEngine;

public class RadiusCalc : MonoBehaviour
{
    public float goalPosition = 100;
    public GameObject mr_1;
    public GameObject mr_2;
    [SerializeField] private float timeTo;
    [SerializeField] private float linger;
    [SerializeField] private float delay;
    [SerializeField] private GameObject toActivate;
    [SerializeField] private AudioClip clip;
    private float aDelta;
    private float a;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    private static readonly int MainThickness = Shader.PropertyToID("MainThickness");
    private static readonly int InnerThickness = Shader.PropertyToID("InnerThickness");

    private void Awake()
    {
        mr_1.GetComponent<Renderer>().material.SetFloat(MainThickness, goalPosition);
        mr_2.GetComponent<Renderer>().material.SetFloat(InnerThickness, goalPosition);
    }

    private void Start()
    {
        AudioManager.instance.PlaySoundEffect(clip);
        aDelta = 1 / timeTo; 
    }

    // Update is called once per frame
    void Update()
    {
        a += aDelta * Time.deltaTime;
        mr_2.transform.localScale = Vector3.Lerp(Vector3.zero, Vector3.one * 25f, a);

        if (a >= 1)
        {
            StartCoroutine(DelayActivate());
        }
    }

    IEnumerator DelayActivate()
    {
        yield return new WaitForSeconds(delay);
        toActivate.SetActive(true);
        Destroy(gameObject, linger);
    }
}
