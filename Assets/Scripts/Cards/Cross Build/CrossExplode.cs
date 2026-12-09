using System.Collections;
using System.Collections.Generic;
using UnityEngine;


[CreateAssetMenu(fileName = "Cross Explode Card", menuName = "Cards/FakeProphet/CrossExplodeCard")]
public class CrossExplode : Card
{
    public float percentageToIncrease;



    public override void Activate()
    {
        PlayerManager.instance.explosionOnHitCrossChance += percentageToIncrease / 100;
        PlayerManager.instance.crossColliderEnabled = true;
        ExplosionPool.instance.PoolMore(2);
    }
    public override float GetCurrentAttributeValue()
    {
        return PlayerManager.instance.explosionOnHitCrossChance * 100;
    }
    public override float GetAttributeValueToIncrease()
    {
        return percentageToIncrease;
    }
    public override bool PreRequisite()
    {
        return AllPlayerSkills.instance.crossSkill.CanEnableCardBuild();
    }
}
