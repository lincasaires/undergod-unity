using System.Collections;
using System.Collections.Generic;
using UnityEngine;


[CreateAssetMenu(fileName = "ObliterateIncreaseSize Card", menuName = "Cards/Obliterate/ObliterateIncreaseSize")]

public class ObliterateIncreaseSize : Card
{
    public float percentageToIncrease = 10;
    public override void Activate()
    {
        base.Activate();
        PlayerManager.instance.obliterateExtraSize += percentageToIncrease / 100;
    }
    public override float GetCurrentAttributeValue()
    {
        return PlayerManager.instance.obliterateExtraSize *100;
    }
    public override float GetAttributeValueToIncrease()
    {
        return percentageToIncrease;
    }
}
