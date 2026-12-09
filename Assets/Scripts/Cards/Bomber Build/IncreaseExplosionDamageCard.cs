using System.Collections;
using System.Collections.Generic;
using UnityEngine;


[CreateAssetMenu(fileName = "Increase Explosion Damage Card", menuName = "Cards/Bomber/IncreaseExplosionDamageCard")]
public class IncreaseExplosionDamageCard : Card
{
    public float percentageToIncrease = 10f;

    public override void Activate()
    {
        PlayerManager.instance.explosionAttackDmgMultiplier += percentageToIncrease/100;
        PlayerManager.instance.UpdateAllAttacksDamages();
    }
    public override float GetCurrentAttributeValue()
    {
        return PlayerManager.instance.GetExplosionDmgPercentage()*100;
    }
    public override float GetAttributeValueToIncrease()
    {
        return percentageToIncrease;
    }
}
