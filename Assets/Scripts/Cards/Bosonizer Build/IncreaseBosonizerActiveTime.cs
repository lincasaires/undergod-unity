using System.Collections;
using System.Collections.Generic;
using UnityEngine;


[CreateAssetMenu(fileName = "Increase Bosonizer ActiveTime Card", menuName = "Cards/Bosonizer/IncreaseBosonizerActiveTimeCard")]

public class IncreaseBosonizerActiveTime : Card
{
    public float timeToIncrease = 1f;

    public override void Activate()
    {
        PlayerManager.instance.bosonizerExtraDuration += timeToIncrease;
        AllPlayerSkills.instance.bosonizerSkill.IncreaseActiveTime(timeToIncrease);
    }
    public override bool PreRequisite()
    {
        return AllPlayerSkills.instance.bosonizerSkill.CanEnableCardBuild();
    }

    public override float GetCurrentAttributeValue()
    {
        return AllPlayerSkills.instance.bosonizerSkill.GetActiveTime();
    }
    public override float GetAttributeValueToIncrease()
    {
        return timeToIncrease;
    }
}
