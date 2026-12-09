using System.Collections;
using System.Collections.Generic;
using UnityEngine;


[CreateAssetMenu(menuName = "Skills/Vampire")]
public class Vampire : Skill
{
    Animator animator;
    public override bool HoldActivate(GameObject player)
    {
        if (CanCast())
        {
            //GetAnimator().SetBool("VampireSkillEnabled", true);
            VampireGiftActivator.instance.CastSkill();
            return true;

        }
        return false;
    }
    public override void BeginCooldown(GameObject player)
    {
        VampireGiftActivator.instance.FinishSkill();
        //GetAnimator().SetBool("VampireSkillEnabled", false); 
    }

    public override void ActivateEquipment()
    {
       // animator = GetAnimator();
        PlayerManager.instance.catHead.GetComponent<Animator>().SetTrigger("DrinkBlood");
        PlayerManager.instance.vampireGift.SetActive(true);
        PlayerManager.instance.bloodAttractionForce += 15f; 
        PlayerManager.instance.bloodCollector.SetActive(true);
        //CardSkillFunctions.instance.EnableBloodCollector(15f);
    }
    //public Animator GetAnimator()
    //{
    //    return PlayerManager.instance.vampireGift.GetComponent<Animator>();
    //}
    public override float GetCoolDown()
    {
        return base.GetCoolDown() + PlayerManager.instance.vampireBaseCooldown;
    }
}
