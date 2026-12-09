using System.Collections;
using System.Collections.Generic;
using UnityEngine;


[CreateAssetMenu(fileName = "Cross LightningBolt Card", menuName = "Cards/FakeProphet/CrossLightningBoltCard")]
public class CrossLightningBolt : Card
{
    public float percentageToIncrease;



    public override void Activate()
    {
        PlayerManager.instance.lightningOnHitCrossChance += percentageToIncrease / 100;
        LightningBoltPool.instance.PoolMore(2);
    }
    public override float GetCurrentAttributeValue()
    {
        return PlayerManager.instance.lightningOnHitCrossChance * 100;
    }
    public override float GetAttributeValueToIncrease()
    {
        return percentageToIncrease;
    }
}
