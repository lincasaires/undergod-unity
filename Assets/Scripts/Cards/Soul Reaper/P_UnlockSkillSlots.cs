using System.Collections;
using System.Collections.Generic;
using UnityEngine;


[CreateAssetMenu(fileName = "UnlockSkillSlot Card", menuName = "Cards/SoulReaper/UnlockSkillSlot")]
public class P_UnlockSkillSlots : SR_SpecialCard
{
    public int maxUnlockedSlots = 2;
    public override void Activate()
    {
        base.Activate();
        UndestructableGameManager.instance.AddUnlockedSkillSlots();
        int currentSlotsEnabled = UndestructableGameManager.instance.GetQntUnlockedSkillSlots();
        Debug.Log("currentSlotsEnabled: " + currentSlotsEnabled);
        SkillMenuManager.instance.EnableSkillSlot(currentSlotsEnabled - 1);
    }

    public override bool PreRequisite()
    {
        return base.PreRequisite() && (UndestructableGameManager.instance.GetQntUnlockedSkillSlots() < maxUnlockedSlots);
    }

    public override int GetSoulCost()
    {
        return base.GetSoulCost() * UndestructableGameManager.instance.GetQntUnlockedSkillSlots() * UndestructableGameManager.instance.GetQntUnlockedSkillSlots();
    }
}
