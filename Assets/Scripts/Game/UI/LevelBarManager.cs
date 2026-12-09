using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class LevelBarManager : MonoBehaviour
{
    public static LevelBarManager instance;
    [SerializeField] private Image levelBarImg;
    [SerializeField] private TextMeshProUGUI levelBarTxt;
    private int inicialPlayerLevel;
    
    private void Awake() {
        levelBarImg.fillAmount = 0;
        if (instance == null){
            instance = this;
        }
    }
    private void Start() {
        PlayerController.instance.ManagePlayerLevel();
        inicialPlayerLevel = PlayerManager.instance.playerAttributes.playerLvl;
    }

    

    public void UpdateLevelBar(float value){
        if(levelBarImg != null){
            //levelBarImg.fillAmount = 0;
            levelBarImg.fillAmount =value;

        }

    }


    public void UpdateLevelBarText()
    {
        levelBarTxt.text = "Level " + PlayerManager.instance.tempPlayerLevel + " / " + inicialPlayerLevel;
    }
}
