using System.Collections;
using System.Collections.Generic;
using UnityEngine;


[CreateAssetMenu(fileName = "Increase Web Size Card", menuName = "Cards/SpiderGoat/IncreaseWebSizeCard")]
public class IncreaseWebSize : Card
{
    public float radiusToIncrease = 1f;

    public override void Activate()
    {
        PlayerManager.instance.webScale += radiusToIncrease;
    }

    public override float GetCurrentAttributeValue()
    {
        return PlayerManager.instance.webScale;
    }
    public override float GetAttributeValueToIncrease()
    {
        return radiusToIncrease;
    }
}
