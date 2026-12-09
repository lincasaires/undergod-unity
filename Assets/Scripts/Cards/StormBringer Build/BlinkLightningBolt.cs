using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "Blink Lightning Bolt Card", menuName = "Cards/StormBringer/BlinkLightningBoltCard")]
public class BlinkLightningBolt : Card
{
    public float percentageToIncrease;
    public bool isStarting = false;
    public override void Activate()
    {
        PlayerManager.instance.blinkCastLightningChance += percentageToIncrease / 100;
        LightningBoltPool.instance.PoolMore(5);
    }

    public override float GetCurrentAttributeValue()
    {
        return PlayerManager.instance.blinkCastLightningChance * 100;
    }
    public override float GetAttributeValueToIncrease()
    {
        return percentageToIncrease;
    }


}
