using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "Upgrade Lightning Bolt Card", menuName = "Cards/StormBringer/UpgradeLightningBoltCard")]
public class UpgradeLightningBoltCard : Card
{
    public int qntExtraLightning;
    public override void Activate()
    {
        PlayerManager.instance.numOfLightningBolt += qntExtraLightning;
        LightningBoltPool.instance.PoolMore(2);
    }

    public override float GetCurrentAttributeValue()
    {
        return PlayerManager.instance.numOfLightningBolt;
    }
    public override float GetAttributeValueToIncrease()
    {
        return qntExtraLightning;
    }
}
