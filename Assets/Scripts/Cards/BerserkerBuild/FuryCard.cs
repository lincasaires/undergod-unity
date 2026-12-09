using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "Fury Card", menuName = "Cards/Berserker/FuryCard")]

public class FuryCard : Card
{
    public float percentageToIncrease = 10;
    public override void Activate()
    {
        PlayerManager.instance.furyDamageFactor += percentageToIncrease/100;
        PlayerManager.instance.UpdateFuryDamage();
    }
    public override float GetCurrentAttributeValue()
    {
        return PlayerManager.instance.GetFuryDmgPercentage()*100;
    }
    public override float GetAttributeValueToIncrease()
    {
        return percentageToIncrease;
    }
}
