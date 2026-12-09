using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public abstract class SR_AttributeCard : SoulReaperCard
{
    public abstract ref float GetAttributeToBeIncreased();
    public float valueToIncrease = 1;

    public override void Activate()
    {
        base.Activate();
        GetAttributeToBeIncreased() += valueToIncrease;
    }

    public override int GetSoulCost()
    {
        return Mathf.RoundToInt(baseSoulCost * (1 + GetCurrentActivations()));
    }
    public override int GetCurrentActivations()
    {
        return Mathf.RoundToInt(GetCurrentAttributeValue() / valueToIncrease);
    }

   
    public override float GetAttributeValueToIncrease()
    {
        return valueToIncrease;
    }
    public override float GetCurrentAttributeValue()
    {
        return GetAttributeToBeIncreased();
    }
}
