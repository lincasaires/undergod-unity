using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "Increase Shuriken Damage Card", menuName = "Cards/RazorMaster/IncreaseShurikenDamageCard")]
public class IncreaseShurikenDamageCard : Card
{
    public float percentageToIncrease = 10f;
    public override void Activate()
    {
        PlayerManager.instance.pentagramDamageMultiplier += percentageToIncrease/100;
        PlayerManager.instance.UpdateAllAttacksDamages();
    }
    public override float GetCurrentAttributeValue()
    {
        return PlayerManager.instance.GetPentagramDmgPercentage() * 100;
    }
    public override float GetAttributeValueToIncrease()
    {
        return percentageToIncrease;
    }
}
