using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class SkillButtonManager : MonoBehaviour
{
    public SkillSlotManager slotManager;
    public Skill skill;
    public int skillIndex;
    public Image image;
    

    public void SetSkill(Skill skillToSet, int skillIndex)
    {
        skill = skillToSet;
        this.skillIndex = skillIndex;
        LoadImage();
    }
    private void LoadImage()
    {
        image.sprite = skill.sprite;
    }

    public void ButtonOnPress()
    {
        slotManager.SetCurrentSkill(skill, skillIndex);
        SkillMenuManager.instance.DestroyAllSkillOptions();
        ToolTipSystem.instance.Hide();
    }
}
