using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "Reroll Card", menuName = "Cards/Grinder/RerollCard")]
public class RerollCard : Card
{
    public int qntToIncrease = 5;
    public override void Activate()
    {
        PlayerManager.instance.IncreaseRerollsQnt(qntToIncrease);
        CardManager.instance.UpdateRerollText();
    }
    public override float GetCurrentAttributeValue()
    {
        return PlayerManager.instance.rerollQnt;
    }
    public override float GetAttributeValueToIncrease()
    {
        return qntToIncrease;
    }
}
