using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "Enemy Shuriken Limit Card", menuName = "Cards/RazorMaster/EnemyShurikenLimitCard")]
public class IncreaseShurikenLimit : Card
{
    public int qntToAdd = 1;
    public override void Activate()
    {
        PlayerManager.instance.deadEnemyPentagramLimit += qntToAdd;
        ShurikenPool.instance.PoolMore(qntToAdd);
    }
    public override float GetCurrentAttributeValue()
    {
        return PlayerManager.instance.deadEnemyPentagramLimit;
    }
    public override float GetAttributeValueToIncrease()
    {
        return qntToAdd;
    }
}
