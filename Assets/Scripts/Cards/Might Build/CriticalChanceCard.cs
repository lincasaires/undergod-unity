using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "Critical Chance Card", menuName = "Cards/Might/CriticalChanceCard")]

public class CriticalChanceCard : Card
{
    public float percentageToIncrease;
    public override void Activate()
    {
        PlayerManager.instance.criticalChance += percentageToIncrease/100;
    }

    public override bool PreRequisite()
    {
        return PlayerManager.instance.criticalChance <= 80f/100;
        
    }
    public override float GetCurrentAttributeValue()
    {
        return PlayerManager.instance.criticalChance*100;
    }
    public override float GetAttributeValueToIncrease()
    {
        return percentageToIncrease;
    }
}
