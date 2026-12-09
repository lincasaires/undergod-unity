using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "Attack Speed Card", menuName = "Cards/SwordMaster/AttackSpeedCard")]
public class AttackSpeedCard : Card
{
    [Tooltip("This*(maxActivations+1) must be 0,4")]
    public float cooldownToDecrease = 0.02f;
    public override void Activate()
    {
        PlayerManager.instance.basicAttackCooldown -= cooldownToDecrease;
        PlayerController.instance.slash2Anim.speed += PlayerController.instance.slash2Anim.speed * 1 / 10;
    }

    public override float GetCurrentAttributeValue()
    {
        return (float)Math.Round(PlayerManager.instance.basicAttackCooldown, 1);
    }
    public override float GetAttributeValueToIncrease()
    {
        return -cooldownToDecrease;
    }
}
