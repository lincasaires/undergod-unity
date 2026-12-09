using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "Enemy Shuriken Duration Card", menuName = "Cards/RazorMaster/EnemyShurikenDurationCard")]
public class EnemyShurikenDuration : Card
{
    public float timeToIncrease;
    public override void Activate()
    {
        PlayerManager.instance.deadEnemyPentagramDuration += timeToIncrease;
    }

    public override float GetCurrentAttributeValue()
    {
        return PlayerManager.instance.deadEnemyPentagramDuration;
    }
    public override float GetAttributeValueToIncrease()
    {
        return timeToIncrease;
    }
}
