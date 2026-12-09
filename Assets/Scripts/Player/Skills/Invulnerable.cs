using System.Collections;
using System.Collections.Generic;
using UnityEngine;
[CreateAssetMenu(menuName = "Skills/Invulnerable")]

public class Invulnerable : Skill
{
    public override bool HoldActivate(GameObject player)
    {
        if(CanCast()){
            SkillsMono.instance.CastInvulnerableSkill(1,1);
            PlayerManager.instance.IncreaseReceiveDamageCooldown(GetActiveTime());
        return true;
        }
        return false;
    }

    public override void BeginCooldown(GameObject player)
    {     
        SkillsMono.instance.CastInvulnerableSkill(1,0);
    }
    public override void ActivateEquipment()
    {
        //PlayerManager.instance.headSpriteRenderer.sprite = PlayerManager.instance.helmetSprite;
        PlayerManager.instance.shield.SetActive(true);
    }

}
