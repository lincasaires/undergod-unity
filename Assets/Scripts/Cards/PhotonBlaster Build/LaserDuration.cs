using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "Laser Duration Card", menuName = "Cards/PhotonBlaster/LaserDurationCard")]
public class LaserDuration : Card
{
    public float durationToIncrease = 4f;
    public override void Activate()
    {
        PlayerManager.instance.laserSummonDuration += durationToIncrease;
    }

    public override float GetCurrentAttributeValue()
    {
        return PlayerManager.instance.laserSummonDuration;
    }
    public override float GetAttributeValueToIncrease()
    {
        return durationToIncrease;
    }
}
