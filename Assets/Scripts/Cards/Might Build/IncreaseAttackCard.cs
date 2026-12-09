using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "Increase Attack Card", menuName = "Cards/Might/IncreaseAttackCard")]


public class IncreaseAttackCard : Card
{
    public float percentageToIncrease;
    
    

    public override void Activate()
    {
        PlayerManager.instance.IncreaseBaseDamage(percentageToIncrease);
        PlayerManager.instance.UpdateAllAttacksDamages();
        ExtraInfoManager.instance.UpdateBaseDamage();
    }
    public override float GetCurrentAttributeValue()
    {
        return PlayerManager.instance.aditionalAttackDmg*100;
    }
    public override float GetAttributeValueToIncrease()
    {
        return percentageToIncrease; 
    }



}
