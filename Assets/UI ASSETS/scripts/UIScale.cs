using UnityEngine;

public class UIScale : MonoBehaviour
{
    [Range(0.25f, 1.3f)]
    public float scale = 1;

    [SerializeField] private Transform[] GameUIObjects;
    // Update is called once per frame
    void Update()
    {
        for (int i = 0; i < GameUIObjects.Length; i++)
        {
            GameUIObjects[i].localScale = Vector3.one * scale;
        }
    }
}
