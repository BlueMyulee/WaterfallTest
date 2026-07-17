using UnityEngine;

public class camslerp : MonoBehaviour
{
    public Transform targ;
    // Update is called once per frame
    void Update()
    {
        gameObject.transform.position = Vector3.Lerp(transform.position, targ.position, 10 * Time.deltaTime);   
    }
}
