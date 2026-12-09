using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "Double Damage Chance Card", menuName = "Cards/Might/DoubleDamageChanceCard")]

public class DoubleDamageCard : Card
{
    public float percentageToIncrease;
    public override void Activate()
    {
        PlayerManager.instance.doubleDamageChance += percentageToIncrease/100;
    }

    public override float GetRarity()
    {
        return 100f;
    }

    
}
