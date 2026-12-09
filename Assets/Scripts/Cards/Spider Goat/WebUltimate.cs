using System.Collections;
using System.Collections.Generic;
using UnityEngine;


[CreateAssetMenu(fileName = "Web Ultimate Card", menuName = "Cards/SpiderGoat/WebUltimateCard")]
public class WebUltimate : Card
{
    public float percentageToIncrease = 100;

    public override void Activate()
    {
        PlayerManager.instance.webUltimate = percentageToIncrease/100;
    }
    public override float GetCurrentAttributeValue()
    {
        return PlayerManager.instance.webUltimate * 100;
    }
    public override float GetAttributeValueToIncrease()
    {
        return percentageToIncrease;
    }
    public override float GetRarity()
    {
        return 100f;
    }

}
