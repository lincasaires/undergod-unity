using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public abstract class SR_SpecialCard : SoulReaperCard
{
    public SR_SpecialCard()
    {
        maxActivations = 1;
        isInfinity = false;
        baseSoulCost = 50000;
     
    }
    

    //public override string GetCardName()
    //{
    //    return skillToBuy.name + "'s Skill";
    //}

    //public override string GetCardDescription()
    //{
    //    string textline = base.GetCardDescription();


    //    for (int i = 0; i < textline.Length; ++i)
    //    {

    //        textline = textline.Replace("{skillToBuy}", skillToBuy.name);
    //    }

    //    return textline;
    //}

    
}
