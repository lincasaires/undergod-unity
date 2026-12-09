using System.Collections;
using System.Collections.Generic;
using UnityEngine;


[CreateAssetMenu(menuName = "Skills/BosonizerSkill")]
public class BosonizerSkill : Skill
{
    public override bool HoldActivate(GameObject player)
    {
        if (CanCast())
        {
            PlayerManager.instance.bosonizerObj.GetComponent<BosonizerActivator>().Activate();

            return true;
        }
        return false;
    }

    public override void BeginCooldown(GameObject player)
    {
        PlayerManager.instance.bosonizerObj.GetComponent<BosonizerActivator>().Deactivate();
    }

    public override float GetActiveTime()
    {
        return base.GetActiveTime() + PlayerManager.instance.bosonizerExtraDuration;
    }

    public override float GetCoolDown()
    {
        return base.GetCoolDown() - PlayerManager.instance.bosonizerExtraDuration + PlayerManager.instance.bosonizerExtraCooldown;
    }

    public override void ActivateEquipment()
    {
        PlayerManager.instance.bosonizerObj.SetActive(true);
    }
}
