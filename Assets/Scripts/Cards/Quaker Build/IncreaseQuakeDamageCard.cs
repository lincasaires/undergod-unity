using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "Increase Quake Damage Card", menuName = "Cards/Quaker/IncreaseQuakeDamageCard")]
public class IncreaseQuakeDamageCard : Card
{
    public float percentageToIncrease = 20f;
    public override void Activate()
    {
        PlayerManager.instance.shockWaveDamageMultiplier += percentageToIncrease/100;
        PlayerManager.instance.UpdateAllAttacksDamages();
    }
    public override float GetCurrentAttributeValue()
    {
        return PlayerManager.instance.GetQuakeDmgPercentage()*100;
    }
    public override float GetAttributeValueToIncrease()
    {
        return percentageToIncrease;
    }
}
