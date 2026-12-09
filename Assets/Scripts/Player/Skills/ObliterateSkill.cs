using System.Collections;
using System.Collections.Generic;
using UnityEngine;


[CreateAssetMenu(menuName = "Skills/Obliterate")]
public class ObliterateSkill : Skill
{


    public override bool HoldActivate(GameObject player)
    {
        if (CanCast())
        {
            CastSkill();
            if (PlayerManager.instance.obliterateUlt)
            {
                CoroutineRunner.instance.RunCoroutine(CastSkill(.5f));
                CoroutineRunner.instance.RunCoroutine(CastSkill(1f));
            }
            return true;

        }
        return false;
    }
    private void CastSkill()
    {
        CardSkillFunctions.instance.CastObliterateSkill(PlayerManager.instance.obliterateWeapon.transform.position, PlayerController.instance.mousePos);
    }
    private IEnumerator CastSkill(float delay)
    {
        yield return new WaitForSeconds(delay);
        CastSkill();

    }
    public override void BeginCooldown(GameObject player)
    {
        base.BeginCooldown(player);
    }


    public override void ActivateEquipment()
    {
        PlayerManager.instance.obliterateWeapon.SetActive(true);
        base.ActivateEquipment();
    }


    public override float GetCoolDown()
    {
        return base.GetCoolDown() + PlayerManager.instance.obliterateBaseCooldown;
    }

}
