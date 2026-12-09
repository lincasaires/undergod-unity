using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "Regen Life Card", menuName = "Cards/Renewer/RegenLifeCard")]
public class RegenLifeCard : Card
{
    public float percentageToRegen;
    public override void Activate()
    {
        PlayerManager.instance.HealPlayer(percentageToRegen);
    }

    

    public override float GetAttributeValueToIncrease()
    {
        return percentageToRegen;
    }

    public override bool PreRequisite()
    {

            float totalHp = PlayerManager.instance.playerAttributes.Health;
            float currentHp = Game_Manager.instance.playerCurrentHp;
            //float minHp = totalHp - totalHp*percentageToRegen/100; 
            //return totalHp > 5 && currentHp < minHp;
            return totalHp > 5 && currentHp < totalHp;

    }
    public override float GetRarity()
    {
        return 100f;
    }
}
