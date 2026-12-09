using System.Collections;
using System.Collections.Generic;
using UnityEngine;


[CreateAssetMenu(fileName = "IncreaseSpikeDamage Card", menuName = "Cards/CrystalSpine/IncreaseSpikeDamageCard")]
public class IncreaseSpikeDamageCard : Card
{
    public float percentageToIncrease = 50f;
    public override void Activate()
    {
        PlayerManager.instance.spikesAttackDamageMultiplier += percentageToIncrease/100;
    }
    public override float GetCurrentAttributeValue()
    {
        return PlayerManager.instance.GetSpikesDmgPercentage() * 100;
    }
    public override float GetAttributeValueToIncrease()
    {
        return percentageToIncrease;
    }
}
