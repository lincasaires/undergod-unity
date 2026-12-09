using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class BossInfoPanel : MonoBehaviour
{
    public static BossInfoPanel instance;

    public Image bossBarImg;
    public TextMeshProUGUI bossInfoText;
    private string originalTxt;

    void Awake()
    {
        if (instance == null)
        {
            instance = this;
        }

    }

    private void Start()
    {
        bossBarImg.fillAmount = 0;
        originalTxt = bossInfoText.text;
    }

    private void LateUpdate()
    {
        //UpdateBossSpawnBar();
        bossInfoText.enabled = !Game_Manager.instance.bossInArea;
    }

    //void UpdateBossSpawnBar()
    //{
    //    float fillValue = Game_Manager.instance.elapsedTime / Game_Manager.instance.bossSpawnTime;

    //    if (fillValue < 1.001f)
    //    {
    //        bossBarImg.fillAmount = Game_Manager.instance.elapsedTime / Game_Manager.instance.bossSpawnTime;
    //        //bossInfoText.text = originalTxt; 
    //    }
    //    //else
    //    //{
    //    //    bossInfoText.text = ""; 
    //    //}
    //}
}
