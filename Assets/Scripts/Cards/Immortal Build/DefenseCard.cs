using System.Collections;
using System.Collections.Generic;
using UnityEngine;
[CreateAssetMenu(fileName = "Defense Card", menuName = "Cards/Immortal/DefenseCard")]
public class DefenseCard : Card
{
    public float percentageToIncrease;
    //public float maxDefensePercentage;
    public override void Activate()
    {
        PlayerManager.instance.defense += percentageToIncrease/100;
    }
    //public override bool PreRequisite()
    //{
    //    return AllPlayerSkills.instance.invulnerable.CanEnableCardBuild();
    //}
    public override float GetCurrentAttributeValue()
    {
        return Mathf.RoundToInt(PlayerManager.instance.defense *100);
    }
    public override float GetAttributeValueToIncrease()
    {
        return percentageToIncrease;
    }
}
