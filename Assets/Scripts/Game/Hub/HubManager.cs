using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class HubManager : MonoBehaviour
{
    public GameObject hub;
    public GameObject playButton;
    public GameObject returnButton;

    public GameObject[] objectsToDisable;
    private void Awake()
    {
        hub.transform.localPosition = new Vector2(0, -6082.59f);
        //returnButton.SetActive(false);
        UndestructableGameManager.instance.SetCursorVisibility(true);
    }
    private void Start()
    {
        Time.timeScale = 1;
        LeanTween.move(hub, Vector2.zero, 6).setEase(LeanTweenType.easeOutCirc).setOnComplete(OnHubAnimationComplete);   
    }
    void OnHubAnimationComplete()
    {
        //if(returnButton != null)
        //returnButton.SetActive(true);
    }

    public void PlayButton() 
    {
        //UnPauseGame();
        SaveAttributes();

        HubSliderManager.instance.hubAnim.SetTrigger("Invade");
        UndestructableGameManager.instance.SetCursorVisibility(false);
        //Cursor.visible = false;
        DisableObjects();
    }
    public void ReturnButton() 
    {
        //UnPauseGame();
        SaveAttributes();
        UndestructableGameManager.instance.SetCursorVisibility(false);
        //Cursor.visible = false;
        DisableObjects();
        UndestructableGameManager.instance.ChangeScene("StartMenu");

    }
    
    void SaveAttributes()
    {
        DataManager.instance.GameData.playerAttributes.swordRange = (PlayerAttributes.BaseSwordSize * HubSliderManager.instance.attributeSliders[0].value / 100) * PlayerAttributes.SwordSizeFactor;
        DataManager.instance.GameData.playerAttributes.moveSpeed = (PlayerAttributes.BaseMoveSpeed * HubSliderManager.instance.attributeSliders[1].value / 100) * PlayerAttributes.MoveSpeedFactor;
        DataManager.instance.GameData.playerAttributes.jumpForce = (PlayerAttributes.BaseJumpForce * HubSliderManager.instance.attributeSliders[2].value / 100) * PlayerAttributes.JumpForceFactor;
        DataManager.instance.GameData.playerAttributes.health = (PlayerAttributes.BaseHealth * HubSliderManager.instance.attributeSliders[3].value / 100) * PlayerAttributes.HealthFactor;
        DataManager.instance.GameData.playerAttributes.knockbackForce = (PlayerAttributes.BaseKnockBackForce * HubSliderManager.instance.attributeSliders[4].value / 100) * PlayerAttributes.KnockBackForceFactor;
        DataManager.instance.GameData.playerAttributes.attackDamage = (PlayerAttributes.BaseDamage * HubSliderManager.instance.attributeSliders[5].value / 100) * PlayerAttributes.DamageFactor;
        DataManager.instance.GameData.playerAttributes.lucky = (PlayerAttributes.BaseLucky * HubSliderManager.instance.attributeSliders[6].value / 100) * PlayerAttributes.LuckyFactor;
        DataManager.instance.GameData.playerAttributes.extraDefense = (PlayerAttributes.BaseDefense * HubSliderManager.instance.attributeSliders[7].value / 100) * PlayerAttributes.DefenseFactor;
        DataManager.instance.GameData.playerAttributes.extraEvasion = (PlayerAttributes.BaseEvasion * HubSliderManager.instance.attributeSliders[8].value / 100) * PlayerAttributes.EvasionFactor;
        DataManager.instance.GameData.playerAttributes.extraCriticalChance = (PlayerAttributes.BaseCriticalChance * HubSliderManager.instance.attributeSliders[9].value / 100) * PlayerAttributes.CriticalChanceFactor;
        DataManager.instance.GameData.playerAttributes.extraCriticalDamage = (PlayerAttributes.BaseCriticalDamage * HubSliderManager.instance.attributeSliders[10].value / 100) * PlayerAttributes.CriticalDamageFactor;
        DataManager.instance.GameData.playerAttributes.extraBerserkTime = (PlayerAttributes.BaseBerserkTime * HubSliderManager.instance.attributeSliders[11].value / 100) * PlayerAttributes.BerserkTimeFactor;
        DataManager.instance.GameData.playerAttributes.extraXpMultiplier = (PlayerAttributes.BaseXpMultiplier * HubSliderManager.instance.attributeSliders[12].value / 100) * PlayerAttributes.XpMultiplierFactor;
        DataManager.instance.GameData.playerAttributes.matchSpeed = (PlayerAttributes.BaseMatchSpeed * HubSliderManager.instance.attributeSliders[13].value / 100) * PlayerAttributes.MatchSpeedFactor;
        DataManager.instance.GameData.playerAttributes.extraReroll = (PlayerAttributes.BaseReroll * HubSliderManager.instance.attributeSliders[14].value / 100) * PlayerAttributes.RerollFactor;
        DataManager.instance.GameData.playerAttributes.extraXpByTime = (PlayerAttributes.BaseXpByTime * HubSliderManager.instance.attributeSliders[15].value / 100) * PlayerAttributes.XpByTimeFactor;
        DataManager.instance.GameData.playerAttributes.extraGoldenCardAttractor = (PlayerAttributes.BaseGoldenCardAttractor * HubSliderManager.instance.attributeSliders[16].value / 100) * PlayerAttributes.GoldenCardAttractorFactor;
        DataManager.instance.GameData.playerAttributes.attackDamagePerLevel = (PlayerAttributes.BaseDamagePerLevel * HubSliderManager.instance.attributeSliders[17].value / 100) * PlayerAttributes.DamagePerLevelFactor;
        DataManager.instance.GameData.playerAttributes.healthPerLevel = (PlayerAttributes.BaseHealthPerLevel * HubSliderManager.instance.attributeSliders[18].value / 100) * PlayerAttributes.HealthPerLevelFactor;
        DataManager.instance.GameData.playerAttributes.extraCriticalDamagePerLevel = (PlayerAttributes.BaseCriticalDamagePerLevel * HubSliderManager.instance.attributeSliders[19].value / 100) * PlayerAttributes.CriticalDamagePerLevelFactor;
        DataManager.instance.GameData.playerAttributes.extraBerserkWrathfulPerLevel = (PlayerAttributes.BaseBerserkWrathfulPerLevel * HubSliderManager.instance.attributeSliders[20].value / 100) * PlayerAttributes.BerserkWrathfulPerLevelFactor;

        DataManager.instance.SaveGame();
    }

    void DisableObjects()
    {
        foreach(GameObject obj in objectsToDisable)
        {
            obj.SetActive(false);
            Destroy(obj);
        }
    }



}
