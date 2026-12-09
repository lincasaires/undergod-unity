using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class SkillsHandler : MonoBehaviour
{
    public Skill skill;
    public Image skillBar;
    public Image activeSkillBar;
    public Image loadingSkillBar;
    public TextMeshProUGUI skillKeyText;

    public float cooldownTime;
    float cooldownTotal;
    float activeTime;

    enum SkillState
    {
        ready,
        active,
        cooldown
    }

    SkillState state = SkillState.ready;

    public KeyCode key;
    public KeyCode key2;

    private void Start()
    {

        UpdateSkillKey();
        LoadSkillBar();
        FillSkillBarToolTip();
    }
    private void LateUpdate()
    {
        UpdateSkillKey();
        LoadSkillBar();
        FillSkillBarToolTip();

    }

    public void UpdateSkillKey()
    {
        if (skill.controlIndex >= 0)
        {
            key = AllPlayerSkills.instance.skillKeys[skill.controlIndex];
            // key = SkillControls.instance.skillKeys[skillControlIndex];

        }
        if (skillKeyText != null)
        {
            skillKeyText.text = key.ToString();
        }
    }

    private void LoadSkillBar()
    {
        skillBar = skill.skillBar;
        activeSkillBar = skill.activeSkillBar;
        loadingSkillBar = skill.loadingSkillBar;
    }
    private void FillSkillBarToolTip()
    {
        if (skillBar != null && skillBar.GetComponent<ToolTipTrigger>() != null)
        {
            skillBar.GetComponent<ToolTipTrigger>().header = skill.name;
            skillBar.GetComponent<ToolTipTrigger>().en_content = skill.description;
            skillBar.GetComponent<ToolTipTrigger>().ptbr_content = skill.descriptionPtBr;
        }

    }


    void Update()
    {
        if (skill.CanCast() && Game_Manager.instance.elapsedTime >= 3)
        {
            try
            {
                switch (state)
                {
                    case SkillState.ready:
                        if (Input.GetKeyDown(key) || key.ToString() == "A")
                        {
                            if (skill.Activate(gameObject))
                            {
                                state = SkillState.active;
                                activeTime = skill.GetActiveTime();
                                FillActiveSkillBar();

                            }
                        }
                        if (Input.GetKey(key) || key.ToString() == "A")
                        {
                            if (skill.HoldActivate(gameObject))
                            {
                                state = SkillState.active;
                                activeTime = skill.GetActiveTime();
                                FillActiveSkillBar();
                            }
                        }
                        if (Input.GetKeyDown(key2) || key2.ToString() == "A")
                        {
                            if (skill.ActivateKey2(gameObject))
                            {
                                state = SkillState.active;
                                activeTime = skill.GetActiveTime();
                                FillActiveSkillBar();

                            }
                        }
                        if (Input.GetKey(key2) || key2.ToString() == "A")
                        {
                            if (skill.HoldActivateKey2(gameObject))
                            {
                                state = SkillState.active;
                                activeTime = skill.GetActiveTime();
                                FillActiveSkillBar();
                            }
                        }

                        if (skill.ConditionActivate(gameObject))
                        {
                            state = SkillState.active;
                            activeTime = skill.GetActiveTime();
                        }
                        break;

                    case SkillState.active:

                        if (activeTime > 0)
                        {
                            FillLoadSkillBar();
                            UpdateActiveSkillBar();
                            skill.WhileIsActive(gameObject);
                            activeTime -= Time.deltaTime;
                        }
                        else
                        {
                            ZeroActiveSkillBar();
                            skill.BeginCooldown(gameObject);
                            state = SkillState.cooldown;
                            cooldownTime = skill.GetCoolDown();
                            cooldownTotal = cooldownTime;

                        }
                        break;
                    case SkillState.cooldown:
                        if (cooldownTime > 0)
                        {
                            //UpdateSkillBar();
                            UpdateLoadingSkillBar();
                            cooldownTime -= Time.deltaTime;
                        }
                        else
                        {
                            ZeroLoadingSkillBar();
                            state = SkillState.ready;
                            LeanPingPong();
                        }
                        break;
                }
            }
            catch (System.Exception e)
            {
                Debug.LogError("Skill Handler error: " + e);
                throw;
            }

        }


    }
    private void FillLoadSkillBar()
    {
        if (loadingSkillBar != null)
            loadingSkillBar.fillAmount = 1;
    }


    public void FillActiveSkillBar()
    {
        if (activeSkillBar != null)
        {
            activeSkillBar.fillAmount = 1;
        }
    }
    public void ZeroActiveSkillBar()
    {
        if (activeSkillBar != null)
        {
            activeSkillBar.fillAmount = 0;
        }
    }
    public void IncreaseActiveTime(float timeToIncrease)
    {
        activeTime += timeToIncrease;
    }

    private void UpdateActiveSkillBar()
    {
        if (activeSkillBar != null)
        {

            activeSkillBar.fillAmount = activeTime * 1 / skill.GetActiveTime();
        }
    }

    private void UpdateLoadingSkillBar()
    {
        if (loadingSkillBar != null && cooldownTotal > 0f)
        {
            loadingSkillBar.fillAmount = cooldownTime / cooldownTotal;
        }
    }
    private void ZeroLoadingSkillBar()
    {
        if (loadingSkillBar != null)
        {
            loadingSkillBar.fillAmount = 0;

        }
    }

    private void LeanPingPong()
    {
        if (skillBar != null)
        {
            LeanTween.scale(skillBar.gameObject, new Vector2(1.5f, 1.5f), 0.15f).setLoopPingPong(1);
        }
    }

    public void ResetCooldown()
    {
        cooldownTime = 0;
        state = SkillState.ready;
        skillBar.fillAmount = 1;
    }

}
