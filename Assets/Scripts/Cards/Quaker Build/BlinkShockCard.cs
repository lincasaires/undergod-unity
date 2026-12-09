using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "Blink Shock Wave Card", menuName = "Cards/Quaker/BlinkShockWaveCard")]
public class BlinkShockCard : Card
{
    //public bool isStarting = false;
    public float percentageToIncrease;

    public override void Activate()
    {
            PlayerManager.instance.shockWaveBlinkChance += percentageToIncrease/100;
    }


    public override float GetCurrentAttributeValue()
    {
        return PlayerManager.instance.shockWaveBlinkChance * 100;
    }
    public override float GetAttributeValueToIncrease()
    {
        return percentageToIncrease;
    }
}
