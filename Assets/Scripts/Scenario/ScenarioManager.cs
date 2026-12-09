using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

public class ScenarioManager : MonoBehaviour
{
    public static ScenarioManager instance;
    // Start is called before the first frame update
    public GameObject bgObj;
    public GameObject globalVolumeObj;
    public Scenario[] scenarios;

    private void Awake() {
        if (instance == null){
            instance = this;
        }
    }
    void Start()
    {
        UpdateScenario();

    }

    private void UpdateScenario(){
        foreach(Scenario scenario in scenarios){
            if(scenario.gameLevel == Game_Manager.instance.gameLevel){
                bgObj.GetComponent<Image>().sprite = scenario.bgSprite;
                //bgObj.GetComponent<Image>().color = scenario.bgColor;
                globalVolumeObj.GetComponent<Volume>().profile = scenario.globalVolumeProfile;
            }
        }
    }
}

[System.Serializable]
public struct Scenario{
    public int gameLevel;
    public Sprite bgSprite;
    //public Color bgColor;
    public VolumeProfile globalVolumeProfile;
    
}
