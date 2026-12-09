using System.Collections;
using System.Collections.Generic;
using UnityEngine;


[CreateAssetMenu(fileName = "Decrease Bosonizer Cooldown Card", menuName = "Cards/Bosonizer/DecreaseBosonizerCooldownCard")]

public class DecreaseBosonizeCooldown : Card
{
    public float timeToDecrease = 1f;

    public override void Activate()
    {
        PlayerManager.instance.bosonizerExtraCooldown -= timeToDecrease;
        //AllPlayerSkills.instance.cobWeb.ResetCooldown();
    }

    public override float GetCurrentAttributeValue()
    {
        return AllPlayerSkills.instance.bosonizerSkill.GetCoolDown();
    }
    public override float GetAttributeValueToIncrease()
    {
        return -timeToDecrease;
    }
}
