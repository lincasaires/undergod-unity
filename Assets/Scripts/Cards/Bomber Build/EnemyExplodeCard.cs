using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "Enemy Explode Card", menuName = "Cards/Bomber/EnemyExplodeCard")]

public class EnemyExplodeCard : Card
{
    public float percentageToIncrease;
    
    

    public override void Activate()
    {
        PlayerManager.instance.deadEnemyCastExplosionChance += percentageToIncrease/100;
        ExplosionPool.instance.PoolMore(10);
    }
    public override float GetCurrentAttributeValue()
    {
        return PlayerManager.instance.deadEnemyCastExplosionChance * 100;
    }
    public override float GetAttributeValueToIncrease()
    {
        return percentageToIncrease;
    }
}
