using System.Collections;
using System.Collections.Generic;
using UnityEngine;


[CreateAssetMenu(fileName = "Increase LightningBolt Damage Card", menuName = "Cards/StormBringer/IncreaseLightningBoltDamageCard")]
public class IncreaseLightningBoltDamageCard : Card
{
    public float percentageToIncrease = 10f;

    public override void Activate()
    {
        PlayerManager.instance.lightningBoltAttackDmgMultiplier += percentageToIncrease / 100;
        PlayerManager.instance.UpdateAllAttacksDamages();
    }
    public override float GetCurrentAttributeValue()
    {
        return PlayerManager.instance.GetLightningBoltDmgPercentage()*100;
    }
    public override float GetAttributeValueToIncrease()
    {
        return percentageToIncrease;
    }
}
