using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using UnityEngine.EventSystems;

public class HubSliderManager : MonoBehaviour
{
    public static HubSliderManager instance;

    public int remainingPoints;
    [SerializeField] private TextMeshProUGUI _remainingPointsText;
    [SerializeField] private TextMeshProUGUI playerLevelText;

    public GameObject hubObj;
    public Animator hubAnim;

    public Slider[] attributeSliders;

    private void Awake()
    {
        if (instance == null)
        {
            instance = this;
        }
        else
        {
            Destroy(gameObject);
        }
        DataManager.instance.LoadGame();

    }

    private void Start()
    {
        remainingPoints = DataManager.instance._playerAttributes.playerLvl;
        _remainingPointsText.text = remainingPoints.ToString("0") + " pts";
        playerLevelText.text = DataManager.instance._playerAttributes.playerLvl.ToString();
        UpdateSliders();
        UpdateRemainingPoints();
        PrintRemainingPoints();

    }
    private void LateUpdate()
    {
        if ((IsClickOutside() || Input.GetKeyDown(KeyCode.Escape)) && transform.localScale.x > 0)
        {
            HideSlidersMenu();
        }
        UpdateSliderInfo();
    }

    public void UpdateRemainingPoints()
    {
        remainingPoints = DataManager.instance._playerAttributes.playerLvl;
        foreach (Slider slider in attributeSliders)
        {
            remainingPoints -= slider.gameObject.GetComponent<AttributeSliderScript>().GetTotalPointCost((int)slider.value);// AttributeSliderScript.GetTotalPointCost((int)slider.value);
        }
        if (remainingPoints > 0)
        {
            ShowSlidersMenu();
        }
        else
        {
            HideSlidersMenu();
        }
    }
    private string FormatNumber(float value)
    {
        // Se for inteiro (sem parte decimal), mostra sem ".0"
        if (Mathf.Approximately(value % 1f, 0f))
            return ((int)value).ToString();

        // Caso contrário, mostra com 1 casa decimal
        return value.ToString("0.0");

    }
    void UpdateSliderInfo()
    {
        attributeSliders[0].gameObject.GetComponent<AttributeSliderScript>().SetAttributeValueText(Mathf.RoundToInt(((PlayerAttributes.BaseSwordSize * attributeSliders[0].value / 100) * PlayerAttributes.SwordSizeFactor + PlayerAttributes.BaseSwordSize)) + " sz");
        attributeSliders[1].gameObject.GetComponent<AttributeSliderScript>().SetAttributeValueText(Mathf.RoundToInt(((PlayerAttributes.BaseMoveSpeed * attributeSliders[1].value / 100) * PlayerAttributes.MoveSpeedFactor + PlayerAttributes.BaseMoveSpeed)) + " vel");
        attributeSliders[2].gameObject.GetComponent<AttributeSliderScript>().SetAttributeValueText(Mathf.RoundToInt(((PlayerAttributes.BaseJumpForce * attributeSliders[2].value / 100) * PlayerAttributes.JumpForceFactor + PlayerAttributes.BaseJumpForce)) + " vel");
        attributeSliders[3].gameObject.GetComponent<AttributeSliderScript>().SetAttributeValueText(Mathf.RoundToInt(((PlayerAttributes.BaseHealth * attributeSliders[3].value / 100) * PlayerAttributes.HealthFactor + PlayerAttributes.BaseHealth)) + " hp");
        attributeSliders[4].gameObject.GetComponent<AttributeSliderScript>().SetAttributeValueText(Mathf.RoundToInt(((PlayerAttributes.BaseKnockBackForce * attributeSliders[4].value / 100) * PlayerAttributes.KnockBackForceFactor + PlayerAttributes.BaseKnockBackForce)) + " force");
        attributeSliders[5].gameObject.GetComponent<AttributeSliderScript>().SetAttributeValueText(Mathf.RoundToInt(((PlayerAttributes.BaseDamage * attributeSliders[5].value / 100) * PlayerAttributes.DamageFactor + PlayerAttributes.BaseDamage)) + " dmg");
        attributeSliders[6].gameObject.GetComponent<AttributeSliderScript>().SetAttributeValueText(Mathf.RoundToInt(((PlayerAttributes.BaseLucky * attributeSliders[6].value / 100) * PlayerAttributes.LuckyFactor)) + "% chance/min");
        attributeSliders[7].gameObject.GetComponent<AttributeSliderScript>().SetAttributeValueText(Mathf.RoundToInt(((PlayerAttributes.BaseDefense * attributeSliders[7].value) * PlayerAttributes.DefenseFactor + PlayerAttributes.BaseDefense)) + "%");
        attributeSliders[8].gameObject.GetComponent<AttributeSliderScript>().SetAttributeValueText(Mathf.RoundToInt(((PlayerAttributes.BaseEvasion * attributeSliders[8].value) * PlayerAttributes.EvasionFactor)) + "%");
        attributeSliders[9].gameObject.GetComponent<AttributeSliderScript>().SetAttributeValueText(Mathf.RoundToInt(((PlayerAttributes.BaseCriticalChance * attributeSliders[9].value) * PlayerAttributes.CriticalChanceFactor + PlayerAttributes.BaseCriticalChance)) + "%");
        attributeSliders[10].gameObject.GetComponent<AttributeSliderScript>().SetAttributeValueText(Mathf.RoundToInt(((PlayerAttributes.BaseCriticalDamage * attributeSliders[10].value) * PlayerAttributes.CriticalDamageFactor + PlayerAttributes.BaseCriticalDamage)) + "%");
        attributeSliders[11].gameObject.GetComponent<AttributeSliderScript>().SetAttributeValueText(Mathf.RoundToInt(((PlayerAttributes.BaseBerserkTime * attributeSliders[11].value / 100) * PlayerAttributes.BerserkTimeFactor)) + "s");
        attributeSliders[12].gameObject.GetComponent<AttributeSliderScript>().SetAttributeValueText(FormatNumber(((PlayerAttributes.BaseXpMultiplier * attributeSliders[12].value / 100) * PlayerAttributes.XpMultiplierFactor)) + "x exp");
        attributeSliders[13].gameObject.GetComponent<AttributeSliderScript>().SetAttributeValueText(FormatNumber(((PlayerAttributes.BaseMatchSpeed * attributeSliders[13].value / 100) * PlayerAttributes.MatchSpeedFactor) + 1) + "x");
        attributeSliders[14].gameObject.GetComponent<AttributeSliderScript>().SetAttributeValueText(Mathf.RoundToInt(((PlayerAttributes.BaseReroll * attributeSliders[14].value / 100) * PlayerAttributes.RerollFactor)) + " rerolls");
        attributeSliders[15].gameObject.GetComponent<AttributeSliderScript>().SetAttributeValueText(FormatNumber(((PlayerAttributes.BaseXpByTime * attributeSliders[15].value / 100) * PlayerAttributes.XpByTimeFactor)) + "x exp/min");
        attributeSliders[16].gameObject.GetComponent<AttributeSliderScript>().SetAttributeValueText(FormatNumber(((PlayerAttributes.BaseGoldenCardAttractor * attributeSliders[16].value / 100) * PlayerAttributes.GoldenCardAttractorFactor)) + " force");
        attributeSliders[17].gameObject.GetComponent<AttributeSliderScript>().SetAttributeValueText("+" + FormatNumber(((PlayerAttributes.BaseDamagePerLevel * attributeSliders[17].value / 100) * PlayerAttributes.DamagePerLevelFactor)) + " dmg/lvl");
        attributeSliders[18].gameObject.GetComponent<AttributeSliderScript>().SetAttributeValueText("+" + FormatNumber(((PlayerAttributes.BaseHealthPerLevel * attributeSliders[18].value / 100) * PlayerAttributes.HealthPerLevelFactor)) + " hp/lvl");
        attributeSliders[19].gameObject.GetComponent<AttributeSliderScript>().SetAttributeValueText("+" + ((PlayerAttributes.BaseCriticalDamagePerLevel * attributeSliders[19].value) * PlayerAttributes.CriticalDamagePerLevelFactor).ToString("F2") + "% critDmg/lvl");
        attributeSliders[20].gameObject.GetComponent<AttributeSliderScript>().SetAttributeValueText("+" + ((PlayerAttributes.BaseBerserkWrathfulPerLevel * attributeSliders[20].value / 100) * PlayerAttributes.BerserkWrathfulPerLevelFactor).ToString("F2") + "%/lvl");

    }
    public void PrintRemainingPoints()
    {
        _remainingPointsText.text = remainingPoints.ToString("0") + " Points";
    }

    public void ShowSlidersMenu()
    {
        LeanTween.scale(gameObject, Vector2.one, .3f).setEase(LeanTweenType.easeOutBack);//.setEaseOutExpo();
    }
    public void HideSlidersMenu()
    {
        LeanTween.scale(gameObject, Vector2.zero, .1f);
    }

    public void SliderPlayButton()
    {
        //UnPauseGame();
        DataManager.instance.GameData.playerAttributes.swordRange = (PlayerAttributes.BaseSwordSize * attributeSliders[0].value / 100) * PlayerAttributes.SwordSizeFactor;
        DataManager.instance.GameData.playerAttributes.moveSpeed = (PlayerAttributes.BaseMoveSpeed * attributeSliders[1].value / 100) * PlayerAttributes.MoveSpeedFactor;
        DataManager.instance.GameData.playerAttributes.jumpForce = (PlayerAttributes.BaseJumpForce * attributeSliders[2].value / 100) * PlayerAttributes.JumpForceFactor;
        DataManager.instance.GameData.playerAttributes.health = (PlayerAttributes.BaseHealth * attributeSliders[3].value / 100) * PlayerAttributes.HealthFactor;
        DataManager.instance.GameData.playerAttributes.knockbackForce = (PlayerAttributes.BaseKnockBackForce * attributeSliders[4].value / 100) * PlayerAttributes.KnockBackForceFactor;
        DataManager.instance.GameData.playerAttributes.attackDamage = (PlayerAttributes.BaseDamage * attributeSliders[5].value / 100) * PlayerAttributes.DamageFactor;
        DataManager.instance.GameData.playerAttributes.lucky = (PlayerAttributes.BaseLucky * attributeSliders[6].value / 100) * PlayerAttributes.LuckyFactor;
        DataManager.instance.GameData.playerAttributes.extraDefense = (PlayerAttributes.BaseDefense * attributeSliders[7].value / 100) * PlayerAttributes.DefenseFactor;
        DataManager.instance.GameData.playerAttributes.extraEvasion = (PlayerAttributes.BaseEvasion * attributeSliders[8].value / 100) * PlayerAttributes.EvasionFactor;
        DataManager.instance.GameData.playerAttributes.extraCriticalChance = (PlayerAttributes.BaseCriticalChance * attributeSliders[9].value / 100) * PlayerAttributes.CriticalChanceFactor;
        DataManager.instance.GameData.playerAttributes.extraCriticalDamage = (PlayerAttributes.BaseCriticalDamage * attributeSliders[10].value / 100) * PlayerAttributes.CriticalDamageFactor;
        DataManager.instance.GameData.playerAttributes.extraBerserkTime = (PlayerAttributes.BaseBerserkTime * attributeSliders[11].value / 100) * PlayerAttributes.BerserkTimeFactor;
        DataManager.instance.GameData.playerAttributes.extraXpMultiplier = (PlayerAttributes.BaseXpMultiplier * attributeSliders[12].value / 100) * PlayerAttributes.XpMultiplierFactor;
        DataManager.instance.GameData.playerAttributes.matchSpeed = (PlayerAttributes.BaseMatchSpeed * attributeSliders[13].value / 100) * PlayerAttributes.MatchSpeedFactor;
        DataManager.instance.GameData.playerAttributes.extraReroll = (PlayerAttributes.BaseReroll * attributeSliders[14].value / 100) * PlayerAttributes.RerollFactor;
        DataManager.instance.GameData.playerAttributes.extraXpByTime = (PlayerAttributes.BaseXpByTime * attributeSliders[15].value / 100) * PlayerAttributes.XpByTimeFactor;
        DataManager.instance.GameData.playerAttributes.extraGoldenCardAttractor = (PlayerAttributes.BaseGoldenCardAttractor * attributeSliders[16].value / 100) * PlayerAttributes.GoldenCardAttractorFactor;
        DataManager.instance.GameData.playerAttributes.attackDamagePerLevel = (PlayerAttributes.BaseDamagePerLevel * attributeSliders[17].value / 100) * PlayerAttributes.DamagePerLevelFactor;
        DataManager.instance.GameData.playerAttributes.healthPerLevel = (PlayerAttributes.BaseHealthPerLevel * attributeSliders[18].value / 100) * PlayerAttributes.HealthPerLevelFactor;
        DataManager.instance.GameData.playerAttributes.extraCriticalDamagePerLevel = (PlayerAttributes.BaseCriticalDamagePerLevel * attributeSliders[19].value / 100) * PlayerAttributes.CriticalDamagePerLevelFactor;
        DataManager.instance.GameData.playerAttributes.extraBerserkWrathfulPerLevel = (PlayerAttributes.BaseBerserkWrathfulPerLevel * attributeSliders[20].value / 100) * PlayerAttributes.BerserkWrathfulPerLevelFactor;
        DataManager.instance.SaveGame();

        hubAnim.SetTrigger("Invade");
        hubObj.SetActive(false);



    }

    public void UpdateSliders()
    {
        foreach (Slider slider in attributeSliders)
        { //restart sliders
            slider.maxValue = 100;
        }


        attributeSliders[0].value = DataManager.instance._playerAttributes.swordRange * 100 / (PlayerAttributes.BaseSwordSize * PlayerAttributes.SwordSizeFactor);
        attributeSliders[1].value = DataManager.instance._playerAttributes.moveSpeed * 100 / (PlayerAttributes.BaseMoveSpeed * PlayerAttributes.MoveSpeedFactor);
        attributeSliders[2].value = DataManager.instance._playerAttributes.jumpForce * 100 / (PlayerAttributes.BaseJumpForce * PlayerAttributes.JumpForceFactor);
        attributeSliders[3].value = DataManager.instance._playerAttributes.health * 100 / (PlayerAttributes.BaseHealth * PlayerAttributes.HealthFactor);
        attributeSliders[4].value = DataManager.instance._playerAttributes.knockbackForce * 100 / (PlayerAttributes.BaseKnockBackForce * PlayerAttributes.KnockBackForceFactor);
        attributeSliders[5].value = DataManager.instance._playerAttributes.attackDamage * 100 / (PlayerAttributes.BaseDamage * PlayerAttributes.DamageFactor);
        attributeSliders[6].value = DataManager.instance._playerAttributes.lucky * 100 / (PlayerAttributes.BaseLucky * PlayerAttributes.LuckyFactor);
        attributeSliders[7].value = DataManager.instance._playerAttributes.extraDefense * 100 / (PlayerAttributes.BaseDefense * PlayerAttributes.DefenseFactor);
        attributeSliders[8].value = DataManager.instance._playerAttributes.extraEvasion * 100 / (PlayerAttributes.BaseEvasion * PlayerAttributes.EvasionFactor);
        attributeSliders[9].value = DataManager.instance._playerAttributes.extraCriticalChance * 100 / (PlayerAttributes.BaseCriticalChance * PlayerAttributes.CriticalChanceFactor);
        attributeSliders[10].value = DataManager.instance._playerAttributes.extraCriticalDamage * 100 / (PlayerAttributes.BaseCriticalDamage * PlayerAttributes.CriticalDamageFactor);
        attributeSliders[11].value = DataManager.instance._playerAttributes.extraBerserkTime * 100 / (PlayerAttributes.BaseBerserkTime * PlayerAttributes.BerserkTimeFactor);
        attributeSliders[12].value = DataManager.instance._playerAttributes.extraXpMultiplier * 100 / (PlayerAttributes.BaseXpMultiplier * PlayerAttributes.XpMultiplierFactor);
        attributeSliders[13].value = DataManager.instance._playerAttributes.matchSpeed * 100 / (PlayerAttributes.BaseMatchSpeed * PlayerAttributes.MatchSpeedFactor);
        attributeSliders[14].value = DataManager.instance._playerAttributes.extraReroll * 100 / (PlayerAttributes.BaseReroll * PlayerAttributes.RerollFactor);
        attributeSliders[15].value = DataManager.instance._playerAttributes.extraXpByTime * 100 / (PlayerAttributes.BaseXpByTime * PlayerAttributes.XpByTimeFactor);
        attributeSliders[16].value = DataManager.instance._playerAttributes.extraGoldenCardAttractor * 100 / (PlayerAttributes.BaseGoldenCardAttractor * PlayerAttributes.GoldenCardAttractorFactor);
        attributeSliders[17].value = DataManager.instance._playerAttributes.attackDamagePerLevel * 100 / (PlayerAttributes.BaseDamagePerLevel * PlayerAttributes.DamagePerLevelFactor);
        attributeSliders[18].value = DataManager.instance._playerAttributes.healthPerLevel * 100 / (PlayerAttributes.BaseHealthPerLevel * PlayerAttributes.HealthPerLevelFactor);
        attributeSliders[19].value = DataManager.instance._playerAttributes.extraCriticalDamagePerLevel * 100 / (PlayerAttributes.BaseCriticalDamagePerLevel * PlayerAttributes.CriticalDamagePerLevelFactor);
        attributeSliders[20].value = DataManager.instance._playerAttributes.extraBerserkWrathfulPerLevel * 100 / (PlayerAttributes.BaseBerserkWrathfulPerLevel * PlayerAttributes.BerserkWrathfulPerLevelFactor);


    }


    //public void OnSliderDragDown()
    //{
    //    downArrow.SetActive(false);
    //}

    public bool IsClickOutside()
    {
        // Verifica se houve clique do mouse
        if (Input.GetMouseButtonDown(0))
        {
            // Cria um PointerEventData com a posição do mouse
            PointerEventData pointerData = new PointerEventData(EventSystem.current)
            {
                position = Input.mousePosition
            };

            // Faz um raycast para detectar objetos sob o clique
            var results = new System.Collections.Generic.List<RaycastResult>();
            EventSystem.current.RaycastAll(pointerData, results);

            // Se o objeto atual NÃO estiver nos resultados, significa que o clique foi fora
            foreach (var result in results)
            {
                if (result.gameObject == gameObject)
                {
                    return false; // clique dentro do objeto
                }
            }

            return true; // clique fora do objeto
        }

        return false; // nenhum clique
    }

}
