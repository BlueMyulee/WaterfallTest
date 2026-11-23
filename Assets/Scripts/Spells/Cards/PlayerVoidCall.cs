using UnityEngine;

[CreateAssetMenu(fileName = "PlayerVoidCall", menuName = "Scriptable Objects/Cards/PlayerVoidCall")]
public class PlayerVoidCall : Card
{
    [SerializeField] private PlayerVoid call;

    public override void PlayCard()
    {
        switch(call)
        {
            case PlayerVoid.Duplicate:
            {
                PlayerScript.instance.duplicating = true;
                break;
            }
        }
    }
}
