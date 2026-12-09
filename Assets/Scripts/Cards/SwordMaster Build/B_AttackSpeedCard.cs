using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;


[CreateAssetMenu(fileName = "B_Attack Speed Card", menuName = "Cards/SwordMaster/B_AttackSpeedCard")]
public class B_AttackSpeedCard : Card
{
    public float cooldownToDecrease = 0.02f;
    public override void Activate()
    {
        PlayerManager.instance.basicAttackCooldown -= cooldownToDecrease;
    }

    public override float GetCurrentAttributeValue()
    {
        return (float)Math.Round(PlayerManager.instance.basicAttackCooldown, 2);
    }
    public override float GetAttributeValueToIncrease()
    {
        return -cooldownToDecrease;
    }
}
