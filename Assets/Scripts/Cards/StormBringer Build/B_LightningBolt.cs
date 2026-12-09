using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "B_Lightning Bolt Card", menuName = "Cards/StormBringer/B_LightningBoltCard")]
public class B_LightningBolt : Card
{
    public float percentageToIncrease;

    public override void Activate()
    {
        PlayerManager.instance.deadEnemyCastLightningChance += percentageToIncrease/100;
        LightningBoltPool.instance.PoolMore(15);
    }

    public override float GetCurrentAttributeValue()
    {
        return PlayerManager.instance.deadEnemyCastLightningChance * 100;
    }
    public override float GetAttributeValueToIncrease()
    {
        return percentageToIncrease;
    }
}
