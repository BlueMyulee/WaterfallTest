using System.Collections;
using System.Collections.Generic;
using UnityEngine;

//AUTHOR: Saturn25
//This script doubles as the manager for the cards both functionally, and visibly through UI (though pretty hardcoded)
public class CardManager : MonoBehaviour
{
    [SerializeField] private Card[] cardObjects; //Cards in the Player's deck (just clarified in inspector for now)
    private Queue<Card> deck; //A queue created from the serialized array above
    [SerializeField] private VisualCard cardA, cardB, cardC; //all 3 Cards on UI
    private Card savedCardA, savedCardB, savedCardC; //the actual 3 card scripts (functionally)

    void Awake()
    {
        //Load deck
        deck = new();
        foreach (Card cardObj in cardObjects)
        {
            deck.Enqueue(cardObj);
        }
    }

    void Start()
    {
        //Subscribe to player singleton event 
        PlayerScript.instance.cardPlayed += TryPlayCard; 

        //Take the first 3 cards of the deck and load their into the UXML elemtns

        savedCardA= deck.Dequeue(); //remove from deck
        cardA.SetValues(savedCardA.color, savedCardA.icon, savedCardA.iconShader, savedCardA.starCount);
        cardA.ready = true; // make the card ready to play

        savedCardB = deck.Dequeue();
        cardB.SetValues(savedCardB.color, savedCardB.icon, savedCardB.iconShader, savedCardB.starCount);
        cardB.ready = true;

        savedCardC = deck.Dequeue();
        cardC.SetValues(savedCardC.color, savedCardC.icon, savedCardC.iconShader, savedCardC.starCount);
        cardC.ready = true;
    }

    //Should I have made a class to connect the card visuals and functions? probably.
    //plays a card based on int (0 = left card, 1 = middle card, 2 = right card)
    private void TryPlayCard(int cardIndex) { 
        switch (cardIndex)
        {
            case 0:
                {
                    if (!cardA.ready) return;

                    float channelTime = savedCardA.channelTime;
                    if (PlayerScript.instance.duplicating && channelTime > 0) channelTime += savedCardA.duplicateDelay;
                    PlayerScript.instance.ChannelLock(channelTime);

                    if (PlayerScript.instance.duplicating) { StartCoroutine(DuplicateCard(savedCardA)); }
                    if (savedCardA.channelTime > 0) StartCoroutine(DelayPlayA());
                    else savedCardA.PlayCard();

                    StartCoroutine(CooldownA(savedCardA.cooldown));
                    break;
                }
            case 1:
                {
                    if (!cardB.ready) return;

                    float channelTime = savedCardB.channelTime;
                    if (PlayerScript.instance.duplicating && channelTime > 0) channelTime += savedCardB.duplicateDelay;
                    PlayerScript.instance.ChannelLock(channelTime);

                    if (PlayerScript.instance.duplicating) StartCoroutine(DuplicateCard(savedCardB));
                    if (savedCardB.channelTime > 0) StartCoroutine(DelayPlayB());
                    else savedCardB.PlayCard();

                    StartCoroutine(CooldownB(savedCardB.cooldown));
                    break;
                }
            case 2:
                {
                    if (!cardC.ready) return;

                    float channelTime = savedCardC.channelTime;
                    if (PlayerScript.instance.duplicating && channelTime > 0) channelTime += savedCardC.duplicateDelay;
                    PlayerScript.instance.ChannelLock(channelTime);


                    if (PlayerScript.instance.duplicating) StartCoroutine(DuplicateCard(savedCardC));
                    if (savedCardC.channelTime > 0) StartCoroutine(DelayPlayC());
                    else savedCardC.PlayCard();

                    StartCoroutine(CooldownC(savedCardC.cooldown));
                    break;
                }
        }
    }
    
    //Yeahh... probably should have made another class..
    private IEnumerator CooldownA(float totalTime)
    {
        cardA.Reset(); //Reset UXML card elemt to be blank
        yield return new WaitForSeconds(totalTime); // wait for cooldown time
        deck.Enqueue(savedCardA); //add the the card back to the deck

        //Get the next card in the deck and load their values
        savedCardA = deck.Dequeue();
        cardA.SetValues(savedCardA.color, savedCardA.icon, savedCardA.iconShader, savedCardA.starCount);
        cardA.ready = true;
    }

    private IEnumerator CooldownB(float totalTime)
    {
        cardB.Reset();
        yield return new WaitForSeconds(totalTime);
        deck.Enqueue(savedCardB);
        savedCardB = deck.Dequeue();
        cardB.SetValues(savedCardB.color, savedCardB.icon, savedCardB.iconShader, savedCardB.starCount);
        cardB.ready = true;
    }

    private IEnumerator CooldownC(float totalTime)
    {
        cardC.Reset();
        yield return new WaitForSeconds(totalTime);
        deck.Enqueue(savedCardC);
        savedCardC = deck.Dequeue();
        cardC.SetValues(savedCardC.color, savedCardC.icon, savedCardC.iconShader, savedCardC.starCount);
        cardC.ready = true;
    }

    private IEnumerator DelayPlayA()
    {
        yield return new WaitForSeconds(savedCardA.delayTime);
        savedCardA.PlayCard();
    }

    private IEnumerator DelayPlayB()
    {
        yield return new WaitForSeconds(savedCardB.delayTime);
        savedCardB.PlayCard();
    }

    private IEnumerator DelayPlayC()
    {
        yield return new WaitForSeconds(savedCardC.delayTime);
        savedCardC.PlayCard();
    }

    private IEnumerator DuplicateCard(Card duplicatedCard)
    {
        PlayerScript.instance.duplicating = false;
        yield return new WaitForSeconds(duplicatedCard.channelTime + duplicatedCard.duplicateDelay);
        duplicatedCard.DuplicatedEffect();
    }
}
