using System.Collections;
using System.Collections.Generic;
using UnityEngine;


[CreateAssetMenu(fileName = "B_Blink Shock Wave Card", menuName = "Cards/Quaker/B_BlinkShockWaveCard")]
public class B_BlinkShockWave : Card
{
    public float percentageToIncrease;
    public override void Activate()
    {

        PlayerManager.instance.shockWaveBlinkChance += percentageToIncrease/100;
    }
    public override bool PreRequisite()
    {
        return AllPlayerSkills.instance.shockWave.CanEnableCardBuild();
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
