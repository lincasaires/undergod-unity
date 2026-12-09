using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "B_Resilient Card", menuName = "Cards/Resilient/B_ResilientCard")]
public class B_Resilient : Card
{
    public float aditionalInvulnerabilityTime;
    public override void Activate()
    {
        //BuildActivate(buildCardType);
        PlayerManager.instance.aditionalReceiveDmgCooldown += aditionalInvulnerabilityTime;
    }
    public override float GetCurrentAttributeValue()
    {
        return PlayerManager.instance.aditionalReceiveDmgCooldown;
    }
    public override float GetAttributeValueToIncrease()
    {
        return aditionalInvulnerabilityTime;
    }
}
