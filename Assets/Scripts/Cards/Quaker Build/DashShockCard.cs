using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "Dash Shock Wave Card", menuName = "Cards/Quaker/DashShockWaveCard")]
public class DashShockCard : Card
{
    public bool isStarting = false;
    public float percentageToIncrease;

    public override void Activate()
    {
        if (!isStarting)
        {
            PlayerManager.instance.shockWaveDashChance += percentageToIncrease / 100;
        }
        else
        {
            PlayerManager.instance.shockWaveStartingDashChance += percentageToIncrease / 100;

        }
    }


    public override float GetCurrentAttributeValue()
    {
        if (!isStarting)
        {
            return PlayerManager.instance.shockWaveDashChance * 100;

        }
        return PlayerManager.instance.shockWaveStartingDashChance * 100;
    }
    public override float GetAttributeValueToIncrease()
    {
        return percentageToIncrease;
    }
}
