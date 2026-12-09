using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "Second Chance Card", menuName = "Cards/Resilient/SecondChanceCard")]
public class SecondChanceCard : Card
{
    public float chanceToAdd;

    public override void Activate()
    {
        PlayerManager.instance.secondChancePercentage += chanceToAdd;
    }
    //public override bool PreRequisite()
    //{
    //    if(PlayerManager.instance.secondChancePercentage > 100-chanceToAdd){
    //        return false;
    //    }
    //    return base.PreRequisite();
    //}

    public override float GetCurrentAttributeValue()
    {
        return PlayerManager.instance.secondChancePercentage;
    }
    public override float GetAttributeValueToIncrease()
    {
        return chanceToAdd;
    }

    public override float GetRarity()
    {
        return 100f;
    }

    // public override string ExtraDescription()
    // {
    //     return "(Current = " + (PlayerManager.instance.secondChancePercentage).ToString("F0") + "%)";
    // }
}
