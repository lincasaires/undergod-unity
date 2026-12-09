using System.Collections;
using System.Collections.Generic;
using UnityEngine;


[CreateAssetMenu(menuName = "Skills/PentagramSkill")]
public class PentagramSkill : Skill
{
    public GameObject pentagramPrefab;
    public override bool HoldActivate(GameObject player)
    {
        if (CanCast())
        {
            SkillsMono.instance.CastPentagramSkill(pentagramPrefab);
            
            return true;
        }
        return false;
    }



    public override void ActivateEquipment()
    {
        PlayerManager.instance.pentagramSkill.SetActive(true);
    }

}
