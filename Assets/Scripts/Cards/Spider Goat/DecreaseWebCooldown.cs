using System.Collections;
using System.Collections.Generic;
using UnityEngine;


[CreateAssetMenu(fileName = "Decrease Web Cooldown Card", menuName = "Cards/SpiderGoat/DecreaseWebCooldownCard")]
public class DecreaseWebCooldown : Card
{
    public float timeToDecrease = 1f;

    public override void Activate()
    {
        PlayerManager.instance.webExtraCooldown -= timeToDecrease;
        //AllPlayerSkills.instance.cobWeb.ResetCooldown();
    }

    public override float GetCurrentAttributeValue()
    {
        return AllPlayerSkills.instance.cobWeb.GetCoolDown();
    }
    public override float GetAttributeValueToIncrease()
    {
        return -timeToDecrease;
    }
}
