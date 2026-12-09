using System.Collections;
using System.Collections.Generic;
using UnityEngine;


[CreateAssetMenu(menuName = "Skills/CrossSkill")]
public class CrossSkill : Skill
{
    public GameObject crossPrefab;
    private GameObject currentCross;
    public override bool HoldActivate(GameObject player)
    {
        if (CanCast())
        {
            currentCross = SkillsMono.instance.CastCrossSkill(crossPrefab);

            return true;
        }
        return false;
    }

    public override void BeginCooldown(GameObject player)
    {
        currentCross.GetComponent<CrossSkillActivator>().DisableCross();
    }

    public override void ActivateEquipment()
    {
        PlayerManager.instance.crossSkill.SetActive(true);
    }
}
