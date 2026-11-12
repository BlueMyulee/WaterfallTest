using UnityEngine;

public class RadiusCalc : MonoBehaviour
{
    public float goalPosition = 100;
    public GameObject mr_1;
    public GameObject mr_2;
    public float timeTo;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    private static readonly int MainThickness = Shader.PropertyToID("MainThickness");
    private static readonly int InnerThickness = Shader.PropertyToID("InnerThickness");

    private void Awake()
    {
        mr_1.GetComponent<Renderer>().material.SetFloat(MainThickness, goalPosition);
        mr_2.GetComponent<Renderer>().material.SetFloat(InnerThickness, goalPosition);
    }

    // Update is called once per frame
    void Update()
    {
        mr_2.transform.localScale = Vector3.Lerp(mr_2.transform.localScale, mr_1.transform.localScale, timeTo * Time.deltaTime);

        if (mr_2.transform.localScale.x > mr_1.transform.localScale.x - 1)
            Destroy(gameObject);
    }
}
