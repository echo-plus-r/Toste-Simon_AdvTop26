using UnityEngine;

public abstract class EffectBase
{
    public CardManager cardManager;

    private int _amount;

    public int amount
    {
        get { return _amount; }
        set { _amount = amount; }
    }

    public abstract void effect();
}
