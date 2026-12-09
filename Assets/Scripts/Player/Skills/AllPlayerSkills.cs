using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class AllPlayerSkills : MonoBehaviour
{
    public static AllPlayerSkills instance;

    public Skill dash;
    public Skill blink;
    public Skill growSpikes;
    public Skill shockWave;
    public Skill invulnerable;
    public Skill laserBeam;
    public Skill lightningBolt;
    public Skill missile;
    public Skill cobWeb;
    public Skill vampire;
    public Skill pentagramSkill;
    public Skill crossSkill;
    public Skill obliterateSkill;
    public Skill mightySkill;
    public Skill bosonizerSkill;
    public List<Skill> skillList = new List<Skill>();


    [HideInInspector] public KeyCode[] skillKeys;

    private void Awake()
    {
        if (instance == null)
        {
            instance = this;
        }
        CreateSkillList();
        skillKeys = new KeyCode[skillList.Count];
        CheckSkillIntegrity();
    }

    private void Start()
    {
        InitSkillKeys();
        LoadPrefSkillKeys();
    }

    public void CreateSkillList()
    {
        skillList.Add(dash);
        skillList.Add(blink);
        skillList.Add(growSpikes);
        skillList.Add(shockWave);
        skillList.Add(invulnerable);
        skillList.Add(laserBeam);
        skillList.Add(lightningBolt);
        skillList.Add(missile);
        skillList.Add(cobWeb);
        skillList.Add(vampire);
        skillList.Add(pentagramSkill);
        skillList.Add(crossSkill);
        skillList.Add(obliterateSkill);
        skillList.Add(mightySkill);
        skillList.Add(bosonizerSkill);
    }
    public int GetSkillIndex(Skill skill)
    {
        int index = -1;
        foreach (Skill listedSkill in skillList)
        {
            index++;
            if (skill == listedSkill)
            {
                return index;
            }
        }
        return 0;
    }
    public void InitSkillKeys()
    {
        foreach (Skill skill in skillList)
        {
            skillKeys[skill.controlIndex] = skill.defaultSkillKey;

        }
    }
    public void LoadPrefSkillKeys()
    {
        foreach (Skill skill in skillList)
        {
            skill.skillKey = (KeyCode)System.Enum.Parse(typeof(KeyCode), PlayerPrefs.GetString("skillKey" + skill.controlIndex.ToString(), skill.defaultSkillKey.ToString()));
            skillKeys[skill.controlIndex] = skill.skillKey;

        }
    }
    public void ResetSkillKeys()
    {
        Debug.Log("reseting skill keys");
        foreach (Skill skill in skillList)
        {
            //skill.skillKey = skill.defaultSkillKey;
            PlayerPrefs.SetString("skillKey" + skill.controlIndex.ToString(), skill.defaultSkillKey.ToString());
        }
    }
    public void CheckSkillIntegrity()
    {
        Debug.Log("CheckingSkillsIntegrity");
        foreach (Skill skill in skillList)
        {

            if (skill.GetIsEnabled() && !skill.GetIsUnlocked())
            {
                Debug.Log("Reseting " + skill);
                skill.SetIsEnabled(false);
            }
            if (skill.GetIsEnabledForOnce())
            {
                skill.SetIsEnabledOnce(false);
            }

        }
    }

    public void EnableSkillBar(Skill skill)
    {
        GameObject skillBar = Instantiate(Game_Manager.instance.skillBarLayout, Game_Manager.instance.skillBarPanel.transform);
        skillBar.GetComponent<SkillBarLayout>().skill = skill;
        LoadSkillBarImg(skillBar, skill);
        skillBar.GetComponent<SkillBarLayout>().habilityKeyConfig.skill = skill;

        skillBar.SetActive(true);
    }
    private void LoadSkillBarImg(GameObject skillBar, Skill skill)
    {
        skillBar.GetComponent<SkillBarLayout>().skillBar.sprite = skill.sprite;
        //skillBar.GetComponent<SkillBarLayout>().activeSkillBar.sprite = skill.sprite;
       // skillBar.GetComponent<SkillBarLayout>().loadingSkillBar.sprite = skill.sprite;

        skill.skillBar = skillBar.GetComponent<SkillBarLayout>().skillBar;
        skill.activeSkillBar = skillBar.GetComponent<SkillBarLayout>().activeSkillBar;
        skill.loadingSkillBar = skillBar.GetComponent<SkillBarLayout>().loadingSkillBar;
    }
    public void DisableAllSkills()
    {
        foreach (Skill skill in skillList)
        {
            if (!skill.isFixed)
            {
                skill.SetIsEnabled(false);

            }

        }
    }
    public void EnableAllSkillBars()
    {
        foreach (Skill skill in skillList)
        {
            if (skill.GetIsEnabled())
            {
                EnableSkillBar(skill);
                skill.ActivateEquipment();

            }

        }
    }
    public List<Skill> GetDisabledSkillList()
    {
        List<Skill> disabledSkillList = new List<Skill>();
        foreach (Skill skill in skillList)
        {
            if (!skill.GetIsEnabled() && !skill.GetIsEnabledForOnce())
            {
                disabledSkillList.Add(skill);
            }
        }
        return disabledSkillList;
    }

    public int QntUnlockedSkills()
    {
        int count = 0;
        foreach (Skill skill in skillList)
        {
            if (skill.GetIsUnlocked() && !skill.isFixed)
            {
                count++;
            }
        }
        return count;
    }


    public void EnableRandomSkillOnce()
    {
        List<Skill> disabledSkillList = GetDisabledSkillList();
        if (disabledSkillList.Count > 0)
        {
            int randomIndex = Random.Range(0, disabledSkillList.Count);
            Skill choosenSkill = disabledSkillList[randomIndex];
            EnableSkillOnce(choosenSkill);

        }
    }

    public void EnableSkillOnce(Skill skill)
    {
        if (skill != null && !skill.GetIsEnabledForOnce() && !skill.GetIsEnabled())
        {
            skill.SetIsEnabled(true);
            skill.SetIsEnabledOnce(true);
            EnableSkillBar(skill);
            skill.ActivateEquipment();

        }
    }
}
