using UnityEngine;
using UnityEngine.UI;

public class VisualCard : MonoBehaviour
{
    [SerializeField] private float starDistance;
    [SerializeField] Image background, icon;
    [SerializeField] RectTransform[] starObjects;
    public bool ready;

    public void SetValues(Color newColor, Sprite newIcon, Material iconShader, int starCount)
    {
        background.color = newColor;
        icon.sprite = newIcon;
        icon.material = iconShader;
        for (int i = 0; i < starCount; i++)
        {
            starObjects[i].gameObject.SetActive(true);
            starObjects[i].GetComponent<Image>().material = iconShader;
            starObjects[i].localPosition = Vector3.right * (i*starDistance - starDistance * ((starCount-1) /2f));
        }
    }

    public void Reset()
    {

        background.color = Color.white;
        icon.sprite = null;
        icon.material = null;
        for (int i = 0; i < starObjects.Length; i ++)
        {
            starObjects[i].gameObject.SetActive(false);
        }
    }
}

