using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "Shock Wave Radius Card", menuName = "Cards/Quaker/ShockWaveRadiusCard")]
public class ShockWaveRadius : Card
{
    public float valueToIncrease = 20f;

    public override void Activate()
    {
        PlayerManager.instance.shockWaveRadius += valueToIncrease;
    }

    public override float GetCurrentAttributeValue()
    {
        return PlayerManager.instance.shockWaveRadius;
    }
    public override float GetAttributeValueToIncrease()
    {
        return valueToIncrease;
    }

}
