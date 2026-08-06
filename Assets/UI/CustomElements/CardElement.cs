
using UnityEditor;
using UnityEngine;
using UnityEngine.TextCore.Text;
using UnityEngine.UIElements;

[UxmlElement]
partial class CardElement : VisualElement
{
    Label _cardName;
    CardColour _cardType = CardColour.None;
    public bool ready = false;
   
    public CardElement()
    {
        _cardName = new();
        _cardName.style.height = Length.Percent(15);
        _cardName.style.width = Length.Percent(75);
        _cardName.style.alignSelf = Align.Center;
        _cardName.text = "";
        _cardName.style.unityTextAlign = TextAnchor.MiddleCenter;
        Add(_cardName);
    }


    [UxmlAttribute]
    public string cardName
    {
        get => _cardName.text;
        set
        {
            _cardName.text = value;
        }
    }

    [UxmlAttribute]
    public CardColour cardType
    {
        get => _cardType;
        set
        {
            _cardType = value;
            switch (value)
            {
                case CardColour.Red:
                    {
                        style.backgroundColor = Color.softRed;
                        break;
                    }
                case CardColour.Blue:
                    {
                        style.backgroundColor = Color.softBlue;
                        break;
                    }
                case CardColour.Green:
                    {
                        style.backgroundColor = Color.softGreen;
                        break;
                    }
                case CardColour.None:
                    {
                        _cardName.text = "";
                        style.backgroundColor = Color.darkGray;
                        break;
                    }
            }
        }
    }
    /*
    [UxmlAttribute("Icon")]
    public Texture2D cardIcon {
        set
        {
            style.backgroundImage = value;
        }
    }
    */

    public void Reset()
    {
        cardType = CardColour.None;
        cardName = "";
        ready = false;
    }
}
