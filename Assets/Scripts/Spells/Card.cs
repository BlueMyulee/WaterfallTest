
using System.Collections;
using UnityEngine;

//AUTHOR: Saturn25
//Card parent class
public abstract class Card : ScriptableObject
{
    [Header("UI Variables")]
    public Color color;
    public Sprite icon;
    public Material iconShader;
    [Range(0, 3)]
    public int starCount;

    [Header("Common Variables")]
    public float cooldown;
    public float duplicateDelay;
    public float channelTime, delayTime;


    public virtual void PlayCard()
    {

    }

    public virtual void DuplicatedEffect()
    {
        PlayCard();
    }


}
