using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "Life Steal Card", menuName = "Cards/Renewer/LifeStealCard")]
public class LifeStealCard : Card
{
    public float percentageToIncrease;

    public override void Activate()
    {
        PlayerManager.instance.lifeStealChance += percentageToIncrease/100;
    }
    public override float GetCurrentAttributeValue()
    {
        return PlayerManager.instance.lifeStealChance * 100;
    }
    public override float GetAttributeValueToIncrease()
    {
        return percentageToIncrease;
    }
    public override float GetRarity()
    {
        return 100f;
    }
    // public override bool PreRequisite()
    // {
    //     if(Game_Manager.instance.gameLevel <= 2){
    //         return false;
    //     }
    //     return base.PreRequisite();
    // }
    // public override string ExtraDescription()
    // {
    //     return "\n(Current = " + (PlayerManager.instance.lifeStealChance*100).ToString("F0") + "% chance to regen " + PlayerManager.instance.lifeStealEffectivity + " life)";
    // }
}
