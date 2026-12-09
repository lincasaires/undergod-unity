using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "BleedingDamage Card", menuName = "Cards/CrystalSpine/BleedingDamageCard")]
public class BleedingDamageCard : Card
{
    public float percentageToIncrease = 50f;
    public override void Activate()
    {
        PlayerManager.instance.bleedDamageMultiplier += percentageToIncrease / 100;
    }
    public override float GetCurrentAttributeValue()
    {
        return PlayerManager.instance.GetBleedingDmgPercentage() * 100;
    }
    public override float GetAttributeValueToIncrease()
    {
        return percentageToIncrease;
    }

    public override bool PreRequisite()
    {
        return AllPlayerSkills.instance.growSpikes.CanEnableCardBuild();
    }
}
