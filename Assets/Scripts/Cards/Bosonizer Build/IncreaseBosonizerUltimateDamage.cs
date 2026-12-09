using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "Increase Ultimate Bosonizer Card", menuName = "Cards/Bosonizer/IncreaseBosonizerUltimateCard")]

public class IncreaseBosonizerUltimateDamage : Card
{
    public float percentageToIncrease = 2;

    public override void Activate()
    {
        PlayerManager.instance.bosonizerDamageFactor += percentageToIncrease / 100;
    }
    public override float GetCurrentAttributeValue()
    {
        return (PlayerManager.instance.bosonizerDamageFactor-1)  * 100;
    }
    public override float GetAttributeValueToIncrease()
    {
        return percentageToIncrease;
    }
}
