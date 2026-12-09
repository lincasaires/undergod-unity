using System.Collections;
using System.Collections.Generic;
using UnityEngine;


[CreateAssetMenu(fileName = "Berserk Upgrade Card", menuName = "Cards/Berserker/BerserkUpgradeCard")]
public class BerserkUpgrade : Card
{
    public float percentageToIncrease;
    public override void Activate()
    {
        PlayerManager.instance.berserkDamage += percentageToIncrease/100;
    }


    public override float GetRarity()
    {
        return 100f;
    }
    public override float GetCurrentAttributeValue()
    {
        return PlayerManager.instance.GetBerserkPercentage();
    }
    public override float GetAttributeValueToIncrease()
    {
        return percentageToIncrease;
    }
    
}
