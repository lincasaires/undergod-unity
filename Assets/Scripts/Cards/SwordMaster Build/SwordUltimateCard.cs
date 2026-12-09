using System.Collections;
using System.Collections.Generic;
using UnityEngine;


[CreateAssetMenu(fileName = "Sword Ultimate Card", menuName = "Cards/SwordMaster/SwordUltimateCard")]
public class SwordUltimateCard : Card
{
    public float percentageToIncrease;
    public override void Activate()
    {
        PlayerManager.instance.swordUlt = true;
        PlayerManager.instance.swordHitCountFactor += percentageToIncrease/100;
    }

    public override float GetAttributeValueToIncrease()
    {
        return percentageToIncrease;
    }
    public override float GetRarity()
    {
        return 100;
    }
}
