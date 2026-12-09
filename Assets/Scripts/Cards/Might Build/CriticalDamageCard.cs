using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "Critical Damage Card", menuName = "Cards/Might/CriticalDamageCard")]
public class CriticalDamageCard : Card
{
    public float percentageToIncrease;
    public override void Activate()
    {
        PlayerManager.instance.criticalDamage += percentageToIncrease/100;
    }
    public override float GetCurrentAttributeValue()
    {
        return Mathf.Round(PlayerManager.instance.criticalDamage * 100);
    }
    public override float GetAttributeValueToIncrease()
    {
        return percentageToIncrease;
    }
}
