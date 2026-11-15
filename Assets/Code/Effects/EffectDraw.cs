using UnityEngine;

public class EffectDraw : EffectBase
{
    public override void effect()
    {
        cardManager.drawToHand();
        cardManager.drawToHand();
    }
}
