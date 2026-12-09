using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class SkillMenuManager : MonoBehaviour
{
    public static SkillMenuManager instance;
    public GameObject[] skillSlots;
    public Sprite unloadedSkillSprite;

    private void Awake()
    {
        if (instance == null)
        {
            instance = this;
        }
    }
    private void Start()
    {
        InitSkillSlots();
    }
    private void OnDisable()
    {
        AllPlayerSkills.instance.DisableAllSkills();
        EnableSelectedSkills();

    }

    public void EnableSelectedSkills()
    {
        foreach (GameObject skillSlot in skillSlots)
        {
            if (skillSlot.activeSelf && skillSlot.GetComponent<SkillSlotManager>().currentSkill != null)
            {
                skillSlot.GetComponent<SkillSlotManager>().currentSkill.SetIsEnabled(true);

            }
        }
    }
    public void InitSkillSlots()
    {
        DisableSkillSlots();
        if (AllPlayerSkills.instance.QntUnlockedSkills() > 0)
        {

            EnableSkillSlot(0);
        }
        if (AllPlayerSkills.instance.QntUnlockedSkills() > 1 && DataManager.instance._playerAttributes.unlockedSkillSlots > 1)
        {

            EnableSkillSlot(1);
        }
        if (AllPlayerSkills.instance.QntUnlockedSkills() > 2 && DataManager.instance._playerAttributes.unlockedSkillSlots > 2)
        {

            EnableSkillSlot(2);
        }
        if (AllPlayerSkills.instance.QntUnlockedSkills() > 3 && DataManager.instance._playerAttributes.unlockedSkillSlots > 3)
        {

            EnableSkillSlot(3);
        }
    }

    public void EnableSkillSlot(int index)
    {
        //if (AllPlayerSkills.instance.growSpikes.GetIsUnlocked())
        //{
        if (!skillSlots[index].activeSelf)
        {
            skillSlots[index].SetActive(true);
            Debug.Log("Slot " + index + " enabled");

        }

        //}
    }

    public void SetSkill(Skill skill, int skillIndex)
    {
        if (skillSlots[0].GetComponent<SkillSlotManager>().currentSkill != null)
        {
            return;
        }
        skillSlots[0].GetComponent<SkillSlotManager>().SetCurrentSkill(skill, skillIndex);
    }
    public void DisableSkillSlots()
    {
        foreach (GameObject skillSlot in skillSlots)
        {
            //skillSlot.transform.localScale = new Vector3(.8f,.8f,.8f);
            skillSlot.SetActive(false);
        }
    }

    public bool CanShowSkill(Skill skill)
    {
        foreach (GameObject skillSlot in skillSlots)
        {
            Skill currentSkill = skillSlot.GetComponent<SkillSlotManager>().currentSkill;
            if (currentSkill == skill)
            {
                return false;
            }
        }
        return true;
    }

    public bool CheckIfThereIsSkillsAvailable()
    {
        int slotCount = 0;
        int unlockedSkillCount = AllPlayerSkills.instance.QntUnlockedSkills();
        foreach (GameObject slot in skillSlots)
        {
            if (slot.activeSelf)
            {
                slotCount++;

            }
        }

        // Debug.Log("slotCount "+slotCount);
        // Debug.Log("unlockedSkillCount " + unlockedSkillCount);
        if (unlockedSkillCount > slotCount)
        {
            return true;
        }
        return false;
    }


    public void DestroyAllSkillOptions()
    {
        foreach (GameObject slot in skillSlots)
        {
            slot.GetComponent<SkillSlotManager>().DestroySkillOptions();

        }

    }

}
