using System.Collections;
using System.Collections.Generic;
using UnityEngine;


[CreateAssetMenu(fileName = "Increase Laser Damage Card", menuName = "Cards/PhotonBlaster/IncreaseLaserDamageCard")]
public class IncreaseLaserDamageCard : Card
{
    public float percentageToIncrease = 25f;
    public override void Activate()
    {
        PlayerManager.instance.laserAttackDamageMultiplier += percentageToIncrease/100;
        PlayerManager.instance.UpdateAllAttacksDamages();
    }
    public override float GetCurrentAttributeValue()
    {
        return PlayerManager.instance.GetLaserBeamDmgPercentage() * 100;
    }
    public override float GetAttributeValueToIncrease()
    {
        return percentageToIncrease;
    }
}
