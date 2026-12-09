using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class SpawnCardBarManager : MonoBehaviour
{
    public static SpawnCardBarManager instance;
    [SerializeField] private Image spawnCardBarImg;
    [SerializeField] private TextMeshProUGUI spawnCardText;

    private void Awake() {
        spawnCardBarImg.fillAmount = 0;
        if (instance == null){
            instance = this;
        }
    }

    

    public void UpdateSpawnCardBar(float value){
        if(spawnCardBarImg != null && DataManager.instance._playerAttributes.playerLvl > 5){
            //spawnCardBarImg.fillAmount = 0;
            spawnCardBarImg.fillAmount =value;

        }
        
    }

    public void UpdateCardBarText()
    {
        spawnCardText.text = "Card Spawn " + Game_Manager.instance.currentInstantiatedCards + " / " + CardBuildManager.instance.GetMaxCardsToInstantiate();
    }
}
