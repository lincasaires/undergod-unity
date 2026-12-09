using System.Collections;
using System.Collections.Generic;
using UnityEngine;


[CreateAssetMenu(fileName = "Sword Damage Card", menuName = "Cards/SwordMaster/SwordDamageCard")]
public class SwordDamageCard : Card
{
    public float percentageToIncrease = 50f;
    public override void Activate()
    {
        PlayerManager.instance.swordDamageMultiplier += percentageToIncrease / 100;
        PlayerManager.instance.UpdateAllAttacksDamages();
    }
    public override float GetCurrentAttributeValue()
    {
        return PlayerManager.instance.GetSwordDmgPercentage()*100;
    }
    public override float GetAttributeValueToIncrease()
    {
        return percentageToIncrease;
    }
}
