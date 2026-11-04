using UnityEngine;

//AUTHOR: Saturn25
//Card parent class
public abstract class Card : ScriptableObject
{
    [Header("Common Variables")]
    //First 2 are needed for UI
    public string cardName; 
    public CardColour cardColor;
    public float cooldown;

    public float duplicateDelay;

    public float channelTime;


    public virtual void PlayCard()
    {
        PlayerScript.instance.ChannelLock(channelTime);
    }

    public virtual void PlayDuplicated()
    {
        PlayCard();
    }
}

//idk.. I was think each card could be part of a subclass or smthm
public enum CardColour
{
    Red, Blue, Green, None
}