using System.Collections;
using System.Collections.Generic;
using UnityEngine;


[CreateAssetMenu(fileName = "SkillBuy Card", menuName = "Cards/SoulReaper/SkillBuy")]
public class SR_Skill : SoulReaperCard
{
    public Skill skillToBuy;
    public SR_Skill()
    {
        maxActivations = 1;
        isInfinity = false;
        baseSoulCost = 5000;
        cardDescription = "Unlocks {skillToBuy} ability permanently";
        cardDescriptionPtBr = "Desbloqueia a habilidade {skillToBuy} permanentemente";
    }
    public override void Activate()
    {
        base.Activate();
        skillToBuy.BuySkill();
        SkillMenuManager.instance.EnableSkillSlot(0);
        SkillMenuManager.instance.SetSkill(skillToBuy, AllPlayerSkills.instance.GetSkillIndex(skillToBuy));
        //AllPlayerSkills.instance.EnableSkillOnce(skillToBuy);
    }

    public override string GetCardName()
    {
        return skillToBuy.name + "'s Skill";
    }

    public override string GetCardDescription()
    {
        string textline = base.GetCardDescription();


        for (int i = 0; i < textline.Length; ++i)
        {

            textline = textline.Replace("{skillToBuy}", skillToBuy.name);
        }

        return textline;
    }

    public override bool PreRequisite()
    {
        return base.PreRequisite() && !skillToBuy.GetIsUnlocked();
    }

}
