using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "Bleeding Rate Card", menuName = "Cards/CrystalSpine/BleedingRateCard")]
public class BleedingRateCard : Card
{
    public float cooldownToDecrease = .1f;
    public override void Activate()
    {
        PlayerManager.instance.bleedCooldown -= cooldownToDecrease;
    }
    public override float GetCurrentAttributeValue()
    {
        return PlayerManager.instance.bleedCooldown;
    }
    public override float GetAttributeValueToIncrease()
    {
        return -cooldownToDecrease;
    }
}
