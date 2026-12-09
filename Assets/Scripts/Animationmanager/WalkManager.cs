using UnityEngine;

public class WalkManager : MonoBehaviour
{
    Animation anim;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        anim = gameObject.GetComponent<Animation>(); 
    }

    // Update is called once per frame
    void Update()
    {
        if(Input.GetKeyDown(KeyCode.W) || Input.GetKeyDown(KeyCode.A) || Input.GetKeyDown(KeyCode.S) || Input.GetKeyDown(KeyCode.D))
        {
            //anim.Stop();
            Debug.Log("I'M FEELING QUITE HUNGRY");
            anim.Play("metarig|Walkmaint");
        }

        if (!Input.GetKey(KeyCode.W) && !Input.GetKey(KeyCode.A) && !Input.GetKey(KeyCode.S) && !Input.GetKey(KeyCode.D))
        {
            anim.Stop();
            Debug.Log("I'M FEELING QUITE FULL");
            anim.Play("metarig|idle");
        }
        else;
    }
}
