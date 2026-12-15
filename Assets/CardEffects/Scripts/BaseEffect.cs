using System;
using UnityEngine;

[CreateAssetMenu(fileName = "CardEffect", menuName = "Scriptable Objects/CardEffects")]
public abstract class BaseEffect : ScriptableObject
{
    // i don't think we need a name here?
    //public new string name;

    // maybe make this a get set, shouldn't be needed, as there's only one carManager at a time
    public CardManagerScript cardManager;

    // specifies the main quantity of a card
    // EX: attack an enemy [amount] many times
    [SerializeField]
    private int _amount;

    // used in a get set, pass values to this so that it can be passed to the "amount" variable
    public int amount
    {
        get
        {
            return _amount;
        }
        set
        {
            _amount = value;
        }
    }


    public abstract void Effect();
}
