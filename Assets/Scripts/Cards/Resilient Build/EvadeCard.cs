using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "Evasion Card", menuName = "Cards/Resilient/EvasionCard")]
public class EvadeCard : Card
{
    public float percentageToIncrease;

    public override void Activate()
    {
        PlayerManager.instance.evasionChance += percentageToIncrease/100;
    }
    public override bool PreRequisite()
    {
        //Debug.Log("EvasionRequisite = " + (PlayerManager.instance.evasionChance <= 60/100) + "/n Current Evasion = " + PlayerManager.instance.evasionChance);
        return PlayerManager.instance.evasionChance <= 8f/10f;
    }

    public override float GetCurrentAttributeValue()
    {
        return Mathf.Round(PlayerManager.instance.evasionChance * 100);
    }
    public override float GetAttributeValueToIncrease()
    {
        return percentageToIncrease;
    }
}
