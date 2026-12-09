using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(menuName = "Skills/Web")]
public class Web : Skill
{
    GameObject web;
    public override bool Activate(GameObject player)
    {
        if(CanCast()){
            web = SkillsMono.instance.CastWeb();
            return true;
        }
        return false;
    }

    public override float GetActiveTime()
    {
        return base.GetActiveTime() + PlayerManager.instance.webExtraDuration;
    }
    public override float GetCoolDown()
    {
        return base.GetCoolDown() - PlayerManager.instance.webExtraDuration + PlayerManager.instance.webExtraCooldown;
    }
    public override void BeginCooldown(GameObject player)
    {
        web.GetComponent<WebActivator>().StartUnscaleAnimation();
        base.BeginCooldown(player);
    }
    public override void ActivateEquipment()
    {
        PlayerManager.instance.spiderLegs.SetActive(true);
    }
}
