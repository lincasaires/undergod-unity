using System.Collections;
using System.Collections.Generic;
using UnityEngine;


[CreateAssetMenu(fileName = "Increase Bullet Damage Card", menuName = "Cards/SharpShooter/Increase Bullet Damage Card")]
public class IncreaseBulletDamageCard : Card
{
    public float percentageToIncrease = 20f;
    public override void Activate()
    {
        PlayerManager.instance.infernoWingsAttackDmgMultiplier += percentageToIncrease/100;
        PlayerManager.instance.UpdateAllAttacksDamages();
    }
}
