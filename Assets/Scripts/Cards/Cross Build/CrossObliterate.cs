using System.Collections;
using System.Collections.Generic;
using UnityEngine;


[CreateAssetMenu(fileName = "Cross Obliterate Card", menuName = "Cards/FakeProphet/CrossObliterateCard")]
public class CrossObliterate : Card
{
    public float percentageToIncrease;



    public override void Activate()
    {
        PlayerManager.instance.obliterateOnHitCrossChance += percentageToIncrease / 100;
    }
    public override float GetCurrentAttributeValue()
    {
        return PlayerManager.instance.obliterateOnHitCrossChance * 100;
    }
    public override float GetAttributeValueToIncrease()
    {
        return percentageToIncrease;
    }

}
