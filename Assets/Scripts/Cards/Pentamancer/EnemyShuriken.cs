using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "Enemy Shuriken Card", menuName = "Cards/RazorMaster/EnemyShurikenCard")]
public class EnemyShuriken : Card
{
    public float percentageToIncrease;
    
    

    public override void Activate()
    {
        PlayerManager.instance.deadEnemyCastPentagramChance += percentageToIncrease/100;
    }

    public override float GetCurrentAttributeValue()
    {
        return PlayerManager.instance.deadEnemyCastPentagramChance * 100;
    }
    public override float GetAttributeValueToIncrease()
    {
        return percentageToIncrease;
    }

}
