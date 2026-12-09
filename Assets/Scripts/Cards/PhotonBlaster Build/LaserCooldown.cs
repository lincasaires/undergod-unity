using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "Laser Cooldown Card", menuName = "Cards/PhotonBlaster/LaserCooldownCard")]
public class LaserCooldown : Card
{
    public float timeToDecrease = 2f;

    public override void Activate()
    {
        PlayerManager.instance.laserSummonCooldown -= timeToDecrease;
    }

    public override float GetCurrentAttributeValue()
    {
        return PlayerManager.instance.laserSummonCooldown;
    }
    public override float GetAttributeValueToIncrease()
    {
        return -timeToDecrease;
    }
}
