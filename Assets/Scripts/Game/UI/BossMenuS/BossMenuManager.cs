using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class BossMenuManager : MonoBehaviour
{
    public static BossMenuManager instance;
    public GameObject deadBossMenu;
    public GameObject deadBossMenuBg;
    public GameObject deadBossMenuBlur;
    public Image deadBossMenuImg;
    public BossMenu[] bossMenus;
    public GameObject[] objToDisable;
    public TextMeshProUGUI headerDescriptionText;
    public TextMeshProUGUI headerSubDescriptionText;
    public TextMeshProUGUI unlockedHabilityDescriptionText;
    public TextMeshProUGUI unlockedHabilitySubDescriptionText;
    public Image unlockedHabilityImg;
    public GameObject blackoutObj;
    public Color blackoutColor;
    private Sprite unlockedHabilitySprite;

    void Awake(){
        if (instance == null){
            instance = this;
        }
        deadBossMenu.transform.localScale = Vector3.zero;
        deadBossMenu.SetActive(false);
        deadBossMenuBg.SetActive(false);
        deadBossMenuBlur.SetActive(false);
    }

    public void Activate( int bossMenuIndex){
        Game_Manager.instance.canOpenCardsMenu = false;
        //PlayerManager.instance.IncreaseReceiveDamageCooldown(float.MaxValue);
        PlayerManager.instance.isVulnerable = false;
        //PlayerManager.instance.canDie = false;
        StartCoroutine(Activator(bossMenuIndex));
        
    }
    IEnumerator Activator(int bossMenuIndex)
    {
        yield return new WaitForSeconds(2.0f);
        OldSoundManager.Play2DSound(OldSoundManager.Sound.KilledBossComemoration,OldSoundManager.Volume.MusicVolume, true);
        yield return new WaitForSeconds(5.0f);
        Game_Manager.instance.deadBossMenuIsActive = true;
        //DisableObjectsToDisable();

        deadBossMenu.SetActive(true);
        deadBossMenuBg.SetActive(true);
        deadBossMenuBlur.SetActive(true);

        if(bossMenus[bossMenuIndex].unlockedHabilitySprite != null){
            unlockedHabilityImg.enabled = true;
            unlockedHabilityImg.sprite = bossMenus[bossMenuIndex].unlockedHabilitySprite;
        }
        deadBossMenuImg.sprite = bossMenus[bossMenuIndex].bossMenuBgSprite;
        headerSubDescriptionText.text = bossMenus[bossMenuIndex].menuDescription;
        headerDescriptionText.text = bossMenus[bossMenuIndex].bossName + " Aberration Slayed";
        bossMenus[bossMenuIndex].Activate();

        unlockedHabilityDescriptionText.text = bossMenus[bossMenuIndex].FillHabilityUnlockedText();
        unlockedHabilitySubDescriptionText.text = bossMenus[bossMenuIndex].unlockedHabilityDescription;
        Game_Manager.instance.PauseGame();
        //DataManager.instance.SaveGame();
    }

    public void Deactivate(){
        //blackoutObj.SetActive(true);
        Game_Manager.instance.deadBossMenuIsActive = false;
        //EnableObjectsToDisable();
        Game_Manager.instance.UnPauseGame();
        //PlayerController.instance.enabled = false;
        deadBossMenu.SetActive(false);
        deadBossMenuBg.SetActive(false);
        deadBossMenuBlur.SetActive(false);
        PlayerManager.instance.isVulnerable = true;

        //LeanTween.color(blackoutObj, blackoutColor, 2f).setIgnoreTimeScale(true).setOnComplete(SaveGameAndLoadHub);
    }
    void SaveGameAndLoadHub()
    {
        DataManager.instance.SaveGame();

        UndestructableGameManager.instance.ChangeScene("HubScene", 2f);

    }
    //void EnableObjectsToDisable()
    //{
    //    foreach (GameObject obj in objToDisable)
    //    {
    //        obj.SetActive(true);
    //    }
    //}

    void DisableObjectsToDisable()
    {
        foreach(GameObject obj in objToDisable)
        {
            obj.SetActive(false);
        }
    }
}
