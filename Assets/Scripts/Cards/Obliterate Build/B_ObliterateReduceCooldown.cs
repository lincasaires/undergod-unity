using System.Collections;
using System.Collections.Generic;
using UnityEngine;


[CreateAssetMenu(fileName = "B_ObliterateReduceCooldown Card", menuName = "Cards/Obliterate/B_ObliterateReduceCooldown")]
public class B_ObliterateReduceCooldown : Card
{
    public float timeToReduce = 3f;
    public Skill skill;

    public override void Activate()
    {
        base.Activate();
        PlayerManager.instance.obliterateBaseCooldown -= timeToReduce;
    }

    public override bool PreRequisite()
    {
        return AllPlayerSkills.instance.obliterateSkill.CanEnableCardBuild();
    }

    public override float GetCurrentAttributeValue()
    {
        return PlayerManager.instance.obliterateBaseCooldown + skill.cooldownTime;
    }
    public override float GetAttributeValueToIncrease()
    {
        return -timeToReduce;
    }
}
