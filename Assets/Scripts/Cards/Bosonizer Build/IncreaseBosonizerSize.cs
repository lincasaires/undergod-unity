using System.Collections;
using System.Collections.Generic;
using UnityEngine;


[CreateAssetMenu(fileName = "Increase Bosonizer Size Card", menuName = "Cards/Bosonizer/IncreaseBosonizerSizeCard")]

public class IncreaseBosonizerSize : Card
{
    public float radiusToIncrease = 1f;

    public override void Activate()
    {
        PlayerManager.instance.bosonizerScale += radiusToIncrease;
    }

    public override float GetCurrentAttributeValue()
    {
        return PlayerManager.instance.bosonizerScale;
    }
    public override float GetAttributeValueToIncrease()
    {
        return radiusToIncrease;
    }
}
