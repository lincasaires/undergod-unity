using System.Collections;
using System.Collections.Generic;
using UnityEngine;


[CreateAssetMenu(fileName = "Explosion Ultimate Card", menuName = "Cards/Bomber/ExplosionUltimateCard")]
public class ExplosionUltimate : Card
{
    public float percentageToIncreasePerExplosion = 100;
    public override void Activate()
    {
        PlayerManager.instance.explosionUltActivated = true;
        PlayerManager.instance.explosionDamageMultiplierFactor = percentageToIncreasePerExplosion/100;
        ExplosionPool.instance.PoolMore(15);
        //MissilePool.instance.PoolMore(15);
    }

    public override float GetAttributeValueToIncrease()
    {
        return percentageToIncreasePerExplosion/100;
    }
    public override float GetRarity()
    {
        return 100f;
    }

    
}
