using System.Collections;
using System.Collections.Generic;
using UnityEngine;
[CreateAssetMenu(fileName = "Upgrade Attack Card", menuName = "Cards/UpgradeAttackCard")]
public class AttackUpgradeCard : Card
{
    public float percentageToIncrease;
    
    

    public override void Activate()
    {
        //PlayerManager.instance.aditionalAttackDmg += Mathf.RoundToInt(PlayerManager.instance.playerAttributes.AttackDamage*percentageToIncrease/100);
        PlayerManager.instance.IncreaseBaseDamage(percentageToIncrease);
        PlayerManager.instance.criticalChance += percentageToIncrease/100;
        PlayerManager.instance.criticalDamage += percentageToIncrease/100;
        PlayerManager.instance.doubleDamageChance += percentageToIncrease/100;


        PlayerManager.instance.UpdateAllAttacksDamages();
    }

    public override float GetRarity()
    {
        return Game_Manager.instance.overWhelmingCardsRarity.upgradeAttackCardRarity/1000;
    }
}
