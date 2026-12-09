using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class TutorialManager : MonoBehaviour
{
    public static TutorialManager instance;
    public TextMeshProUGUI tutorialTextField;
    public GameObject tutorialTextBg;
    public GameObject tutorialObj;
    public GameObject tutorialPart1Obj;
    //public GameObject tutorialPart2Obj;
    public GameObject finishedTutorialPanel;
    public GameObject[] objectsToDisable;
    public GameObject[] disableOnAwake;

    public GameObject blackoutObj;
    public Color blackoutColor;

   

    private void Awake() {
        if (instance == null){
                instance = this;
        }   
    }
    

    public void FinishTutorial(){
        StartCoroutine(Activator());
        DisableObjectsToDisable();
    }
    IEnumerator Activator()
    {
        yield return new WaitForSeconds(2.0f);
        //OldSoundManager.Play2DSound(OldSoundManager.Sound.KilledBossComemoration,OldSoundManager.Volume.MusicVolume, true);
        yield return new WaitForSeconds(5.0f);
        tutorialTextBg.SetActive(false);

        finishedTutorialPanel.SetActive(true);
        Game_Manager.instance.PauseGame();
        MouseCursor.instance.SetCursor(MouseCursor.instance.arrowCursor);
    }

    public void Deactivate(){
        //Game_Manager.instance.UpdateSliders();
        blackoutObj.SetActive(true);
        //blackoutObj.GetComponent<SpriteRenderer>().color = blackoutColor;
        Game_Manager.instance.UnPauseGame();
       // PlayerController.instance.enabled = false;
        //DisableObjectsToDisable();
        LeanTween.color(blackoutObj, blackoutColor, 2f).setIgnoreTimeScale(true).setOnComplete(SaveGameAndLoadHub);
        
    }
    void SaveGameAndLoadHub()
    {
        DataManager.instance.SaveGame();

        UndestructableGameManager.instance.ChangeScene("HubScene", 2f);

    }

    void DisableObjectsToDisable()
    {
        foreach(GameObject obj in objectsToDisable)
        {
            obj.SetActive(false);
        }
    }
    public void DisableObjectsToDisableOnAwake()
    {
        foreach(GameObject obj in disableOnAwake)
        {
            obj.SetActive(false);
        }
    }

    private void OnDestroy() {
        Destroy(tutorialObj);
    }
}
