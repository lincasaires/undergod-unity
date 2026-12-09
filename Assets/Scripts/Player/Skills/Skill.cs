using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class Skill : ScriptableObject
{
    public new string name;
    public string description;
    public string descriptionPtBr;
    public float cooldownTime;
    public float activeTime;
    public int controlIndex = -1;
    public int unlockerBoss = -1;
    public KeyCode skillKey;
    public KeyCode defaultSkillKey;
    public bool isEnabled = false;
    public bool isEnabledOnce = false;
    public bool isFixed = false;
    public Sprite sprite;
    [HideInInspector]public Image skillBar;
    [HideInInspector]public Image activeSkillBar;
    [HideInInspector]public Image loadingSkillBar;

    public virtual bool Activate(GameObject player){return false;}
    public virtual bool CanCast(){return GetIsEnabled() || GetIsEnabledForOnce();}
    public virtual bool CanEnableCardBuild(){return GetIsEnabled() || GetIsEnabledForOnce();}
    public virtual bool HoldActivate(GameObject player){return false;}
    public virtual bool ActivateKey2(GameObject player){return false;}
    public virtual bool HoldActivateKey2(GameObject player){return false;}
    public virtual bool ConditionActivate(GameObject player){return false;}
    public virtual bool GetIsUnlocked(){
        bool isUnlocked = DataManager.instance.deadBosses[unlockerBoss] || GetIsBought();
        //Debug.Log(name+" isUnlocked = " + isUnlocked); 
        return isUnlocked; 
    }
    public virtual bool GetIsEnabled(){return isEnabled;}
    public virtual void SetIsEnabled(bool enable){isEnabled = enable; }
    public virtual void BuySkill(){ DataManager.instance._playerAttributes.boughtSkills.Add(name); }
    public virtual bool GetIsBought(){return DataManager.instance._playerAttributes.boughtSkills.Contains(name); }
    public virtual void SetIsEnabledOnce(bool enableOnce) { isEnabledOnce = enableOnce; }// Debug.Log(name + " isEnabledOnce: " + isEnabledOnce); }
    public virtual bool GetIsEnabledForOnce(){return isEnabledOnce;}
    public virtual void WhileIsActive(GameObject player){}
    public virtual void BeginCooldown(GameObject player){}
    public virtual void ResetCooldown(){
        foreach (SkillsHandler skillHandler in Game_Manager.instance.skillsHandlers)
        {
            if (skillHandler.skill == this)
            {
                skillHandler.ResetCooldown();
                break;
            }
        }
    }
    public virtual void IncreaseActiveTime(float timeToIncrease)
    {
        foreach (SkillsHandler skillHandler in Game_Manager.instance.skillsHandlers)
        {
            if (skillHandler.skill == this)
            {
                skillHandler.IncreaseActiveTime(timeToIncrease);
                break;
            }
        }
    }
    public virtual void SkillReadyEffect(GameObject player){}
    public virtual void ActivateEquipment(){}
    public virtual float GetCoolDown(){ return cooldownTime; }
    public virtual float GetActiveTime(){ return activeTime; }
}
