using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "B_PotionCard", menuName = "Cards/Renewer/B_PotionCard")]
public class B_Potion : Card
{
    public float percentageToRegen;
    public override void Activate()
    {
        //BuildActivate(buildCardType);
        float currentHp = Game_Manager.instance.playerCurrentHp;
        float hpToRegen = PlayerManager.instance.playerAttributes.Health*percentageToRegen/100;
        if(currentHp > PlayerManager.instance.playerAttributes.Health * (1f - percentageToRegen/100))
            Game_Manager.instance.playerCurrentHp = PlayerManager.instance.playerAttributes.Health;
        else
            Game_Manager.instance.playerCurrentHp += hpToRegen;

        LifeBarManager.instance.UpdateLifeBar(false);
        PlayerManager.instance.UpdateFuryDamage();
    }

    public override bool PreRequisite()
    {
        float totalHp = PlayerManager.instance.playerAttributes.Health;
        float currentHp = Game_Manager.instance.playerCurrentHp;
        //float minHp = totalHp - totalHp*percentageToRegen/100; 
        //return totalHp > 5 && currentHp < minHp;
        return totalHp > 5 && currentHp < totalHp;

    }

   
    public override float GetAttributeValueToIncrease()
    {
        return percentageToRegen;
    }
}
