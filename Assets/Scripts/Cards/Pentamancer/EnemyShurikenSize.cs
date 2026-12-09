using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "Enemy Shuriken Size Card", menuName = "Cards/RazorMaster/EnemyShurikenSizeCard")]
public class EnemyShurikenSize : Card
{
    public float sizeToIncrease = .2f;
    public override void Activate()
    {
        PlayerManager.instance.deadEnemyPentagramSize += sizeToIncrease;
    }

    public override float GetCurrentAttributeValue()
    {
        return PlayerManager.instance.deadEnemyPentagramSize;
    }
    public override float GetAttributeValueToIncrease()
    {
        return sizeToIncrease;
    }
}
