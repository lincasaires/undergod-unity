using System.Collections;
using System.Collections.Generic;
using UnityEngine;


[CreateAssetMenu(menuName = "Skills/Mighty")]
public class MightySkill : Skill
{
    public float percentDamageToincrease = 1000;
    public override bool HoldActivate(GameObject player)
    {
        if (CanCast())
        {

            PlayerManager.instance.mightySkillDamageMultiplier = percentDamageToincrease / 100;
            PlayerManager.instance.mightyCrownLight.SetActive(true);
            return true;
        }
        return false;
    }

    public override void BeginCooldown(GameObject player)
    {
        PlayerManager.instance.mightySkillDamageMultiplier = 0;
        PlayerManager.instance.mightyCrownLight.SetActive(false);
    }
    public override void ActivateEquipment()
    {
        PlayerManager.instance.mightyCrown.SetActive(true);
    }

}
