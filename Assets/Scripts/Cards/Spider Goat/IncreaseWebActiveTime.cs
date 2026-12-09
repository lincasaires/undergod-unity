using System.Collections;
using System.Collections.Generic;
using UnityEngine;



[CreateAssetMenu(fileName = "Increase Web ActiveTime Card", menuName = "Cards/SpiderGoat/IncreaseWebActiveTimeCard")]
public class IncreaseWebActiveTime : Card
{
    public float timeToIncrease = 1f;

    public override void Activate()
    {
        PlayerManager.instance.webExtraDuration += timeToIncrease;
        AllPlayerSkills.instance.cobWeb.IncreaseActiveTime(timeToIncrease);
    }
    public override bool PreRequisite()
    {
        return AllPlayerSkills.instance.cobWeb.CanEnableCardBuild();
    }

    public override float GetCurrentAttributeValue()
    {
        return AllPlayerSkills.instance.cobWeb.GetActiveTime();
    }
    public override float GetAttributeValueToIncrease()
    {
        return timeToIncrease;
    }

}
