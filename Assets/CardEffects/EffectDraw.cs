using UnityEngine;

[CreateAssetMenu(fileName = "EffectDraw", menuName = "Scriptable Objects/EffectDraw")]
public class EffectDraw : CardEffects
{
    public override void Effect()
    {
        for (int i = 0; i < amount; i++) 
        {
            cardManager.drawToHand();
        }
    }
}
