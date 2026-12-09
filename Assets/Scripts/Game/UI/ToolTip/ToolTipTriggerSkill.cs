using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;

public class ToolTipTriggerSkill : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler
{
    private string content;
    private string header;
    public SkillButtonManager skillButtonManager;
    private Skill skill;

    private void Start()
    {
        if (skillButtonManager == null)
        {
            skillButtonManager = GetComponent<SkillButtonManager>();
        }
        FillHeaderWithSkillName();
    }

    private void FillHeaderWithSkillName()
    {
        if (skillButtonManager.skill != null)
        {
            skill = skillButtonManager.skill;
            header = skill.name;
            if (UndestructableGameManager.instance.currentLanguage == LanguageManager.Languages.PortugueseBr)
            {
                content = skill.descriptionPtBr;
            }
            else content = skill.description;
        }

    }
    public void OnPointerEnter(PointerEventData eventData)
    {
        ToolTipSystem.instance.Show(content, header);
        ToolTip.instance.UpdateToolTipPosition();
    }

    public void OnPointerExit(PointerEventData eventData)
    {
        ToolTipSystem.instance.Hide();
    }

    
}
