using System.Collections;
using System.Collections.Generic;
using UnityEngine;


[CreateAssetMenu(fileName = "Increase Life Card", menuName = "Cards/Renewer/IncreaseLifeCard")]
public class IncreaseLifeCard : Card
{
    public float percentageToIncrease = 100;
    public override void Activate()
    {
        //PlayerManager.instance.playerAttributes.health += PlayerManager.instance.playerAttributes.Health * valueToIncrease/100;
        PlayerManager.instance.IncreaseHealthMultiplier(percentageToIncrease/100);
        
        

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
