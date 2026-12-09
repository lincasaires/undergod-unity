using System.Collections;
using System.Collections.Generic;
using UnityEngine;


[CreateAssetMenu(fileName = "Xp Multiplier Card", menuName = "Cards/Grinder/XpMultiplierCard")]
public class XpMultiplierCard : Card
{
    public float valueToIncrease = 1;
    public override void Activate()
    {
        PlayerManager.instance.IncreaseXpMultiplier(valueToIncrease);
        ExtraInfoManager.instance.UpdateExpText();
    }

    public override float GetCurrentAttributeValue()
    {
        return PlayerManager.instance.GetXpMultiplier();
    }
    public override float GetAttributeValueToIncrease()
    {
        return valueToIncrease;
    }
}
