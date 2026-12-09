using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;

public class SkillSlotManager : MonoBehaviour
{
    public GameObject skillTemplate;
    public Image image;
    public GameObject viewPort;
    public GameObject downArrow;
    public Skill currentSkill;
    public int defaultSkillIndex;
    public int nullSkillIndex = 999;
    public RectTransform rect;
    private Vector3 defaultScale;
    public float increaseScaleFactor = 1.03f;

    private void Awake()
    {
        rect = GetComponent<RectTransform>();
        skillTemplate.SetActive(false);
        LoadCurrentSkill();
    }
    private void Start()
    {
        skillTemplate.GetComponent<GrowWhenPointerAbove>().enabled = true;
        defaultScale = transform.localScale;
        downArrow.SetActive(SkillMenuManager.instance.CheckIfThereIsSkillsAvailable());
    }

    private void LateUpdate()
    {
        if (Input.GetMouseButtonDown(0))
        {
            Vector2 mousePos = Input.mousePosition;

            if (ClickedOut(mousePos))
            {
                DestroySkillOptions(0.2f);
                //HideAvailableSkills();
            }
        }
        if (transform.localScale.x == 0)
        {
            transform.localScale = new Vector2(0.8f, 0.8f);
        }
        downArrow.SetActive(SkillMenuManager.instance.CheckIfThereIsSkillsAvailable() && !SkillOptionsAreVisible());
    }

    private bool ClickedOut(Vector2 mousePos)
    {
        return !RectTransformUtility.RectangleContainsScreenPoint(rect, mousePos)
                        && !RectTransformUtility.RectangleContainsScreenPoint(viewPort.GetComponent<RectTransform>(), mousePos);
    }
    private bool SkillOptionsAreVisible()
    {
        return viewPort.transform.childCount > 0;
    }

    public void ShowAvailableSkills()
    {
        SkillMenuManager.instance.DestroyAllSkillOptions();
        if (!SkillOptionsAreVisible())
        {

            int index = -1;

            foreach (Skill skill in AllPlayerSkills.instance.skillList)
            {
                index++;
                if (skill.GetIsUnlocked() && SkillMenuManager.instance.CanShowSkill(skill) && !skill.isFixed)
                {
                    GameObject template = Instantiate(skillTemplate, Vector3.zero, Quaternion.identity, viewPort.transform);
                    template.GetComponent<SkillButtonManager>().SetSkill(skill, index);
                    template.SetActive(true);
                }
            }
            // Pega o componente VerticalLayoutGroup do objeto alvo
            VerticalLayoutGroup layoutGroup = viewPort.GetComponent<VerticalLayoutGroup>();

            if (layoutGroup != null)
            {
                // Define o valor inicial
                layoutGroup.spacing = -116;

                // Usa LeanTween para animar o spacing até -33 em 0.1s
                LeanTween.value(viewPort, -116f, -33f, 0.3f).setEase(LeanTweenType.easeOutBack)
                    .setOnUpdate((float val) =>
                    {
                        layoutGroup.spacing = val;
                    });
            }

        }

    }

    private void HideAvailableSkills()
    {
        VerticalLayoutGroup layoutGroup = viewPort.GetComponent<VerticalLayoutGroup>();

        if (layoutGroup != null)
        {
           
            // Define o valor inicial
            layoutGroup.spacing = -30;

            // Usa LeanTween para animar o spacing até -33 em 0.1s
            LeanTween.value(viewPort, -30f, -121f, 0.3f).setEase(LeanTweenType.easeOutBack)
                .setOnUpdate((float val) =>
                {
                    layoutGroup.spacing = val;
                });
        }
    }
    public void SetCurrentSkill(Skill skill, int skillIndex)
    {
        //if (currentSkill != null)
        //{
        //    currentSkill.SetIsEnabled(false);
        //}
        currentSkill = skill;
        currentSkill.SetIsEnabled(true);
        PlayerPrefs.SetInt(gameObject.ToString(), skillIndex);
        image.sprite = currentSkill.sprite;
    }

    public void LoadCurrentSkill()
    {
        //PlayerPrefs.DeleteKey(gameObject.ToString());
        int currentIndex = PlayerPrefs.GetInt(gameObject.ToString(), nullSkillIndex); //defaultSkillIndex
        if (currentIndex != -1 && currentIndex != nullSkillIndex)
        {
            Skill skill = AllPlayerSkills.instance.skillList[currentIndex];
            //Debug.Log("Loading Current skill index " + currentIndex + " name: " + skill.name);
            if (skill.GetIsUnlocked())
            {
                SetCurrentSkill(skill, currentIndex);
                //Debug.Log(skill.name + " loaded!");

            }
            return;
        }

        Debug.Log("Ccccan't load");
        image.sprite = SkillMenuManager.instance.unloadedSkillSprite;

    }

    public void DestroySkillOptions()
    {
        foreach (Transform child in viewPort.transform)
        {
            Destroy(child.gameObject);
        }

    }
    public void DestroySkillOptions(float time)
    {
        foreach (Transform child in viewPort.transform)
        {
            Destroy(child.gameObject, time);
        }

    }
}
