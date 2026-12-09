using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class BuildMenuManager : MonoBehaviour
{ public static BuildMenuManager instance;
    private List<BuildPanel> buildPanels = new List<BuildPanel>();
    public List<UpgradeColors> upgradeColors;
    public GameObject buildPanelObjPrefab;
    public enum DistanceFromUpgradeEnums{
        Far,
        Close,
        VeryClose,
        Point
    }
    
    private void Awake() {
        if(instance == null){
            instance = this;
        }
    }
    private void LateUpdate()
    {
        //AllChildrenSetActive(!UndestructableGameManager.instance.isRecordingMode || Game_Manager.instance.cardsMenuIsActive || PlayerManager.instance.isDead);
        AllChildrenSetActive(Game_Manager.instance.cardsMenuIsActive || PlayerManager.instance.isDead || Game_Manager.instance.isPaused);
    }


    public void UpdateBuildPanel(CardBuildManager.BuildCardType build, int qntActivations, int qntBuildCards){
        BuildPanel buildPanel = FindBuildPanel(build);
        FillBuildPanelObj(buildPanel, qntActivations, qntBuildCards);

    }
    private BuildPanel FindBuildPanel(CardBuildManager.BuildCardType buildToFind){
        BuildPanel buildPanel = buildPanels.Find(variable => variable.build == buildToFind);
        bool panelExists = !buildPanel.Equals(default(BuildPanel));

        if(!panelExists)
        {
            buildPanel = CreateNewPanel(buildToFind);
        }
        return buildPanel;
    }

    private BuildPanel CreateNewPanel(CardBuildManager.BuildCardType buildToFind)
    {
        BuildPanel buildPanel;
        buildPanels.Add(new BuildPanel
        {
            build = buildToFind,
            buildPanelObj = Instantiate(buildPanelObjPrefab, Vector3.zero, Quaternion.identity, transform)
        }
        );
        buildPanel = buildPanels.Find(variable => variable.build == buildToFind);
        return buildPanel;
    }

    private void FillBuildPanelObj(BuildPanel buildPanel, int qntActivations, int qntBuildCards)
    {
        LoadBgImageColor(buildPanel, qntBuildCards);
        LoadIcon(buildPanel);
        LoadToolTip(buildPanel);
        UpdateCounter(buildPanel, qntActivations);
    }

    void AllChildrenSetActive(bool active)
    {
        int children = transform.childCount;
        for (int i = 0; i < children; ++i)
        {
            transform.GetChild(i).gameObject.SetActive(active) ;

        }
    }

    private void UpdateCounter(BuildPanel buildPanel, int qntActivations)
    {
        TextMeshProUGUI textMesh =buildPanel.buildPanelObj.GetComponentInChildren<TextMeshProUGUI>();
        textMesh.text = qntActivations.ToString() + "/15";
    }

    private void LoadIcon(BuildPanel buildPanel)
    {
        //buildPanel.buildPanelObj.transform.GetChild(2).GetComponent<Image>().sprite = buildAndIcons.Find(variable => variable.build == buildPanel.build).icon;
        buildPanel.buildPanelObj.transform.GetChild(2).GetComponent<Image>().sprite = CardManager.instance.GetBuildCardIcon(buildPanel.build);
        
    }

    private void LoadBgImageColor(BuildPanel buildPanel, int qntBuildCardsLeft)
    {
        DistanceFromUpgradeEnums distanceFromUpgrade = qntBuildCardsLeft switch
        {
            >= 10 => DistanceFromUpgradeEnums.Far,
            >= 5 => DistanceFromUpgradeEnums.Close,
            //>= 4 => DistanceFromUpgradeEnums.VeryClose,
            >= 1 => DistanceFromUpgradeEnums.VeryClose,
            _ => DistanceFromUpgradeEnums.Point
        };

        Sprite sprite = upgradeColors.Find(variable => variable.distanceFromUpgrade == distanceFromUpgrade).sprite;
        //Color spriteColor = upgradeColors.Find(variable => variable.distanceFromUpgrade == distanceFromUpgrade).spriteColor;
        Image bgImage = buildPanel.buildPanelObj.transform.GetChild(0).GetComponent<Image>();
        //Image spriteImage = buildPanel.buildPanelObj.GetComponentInChildren<Image>();
        bgImage.sprite = sprite;
        //spriteImage.color = spriteColor;
    }
    private void LoadToolTip(BuildPanel buildPanel)
    {
        buildPanel.buildPanelObj.GetComponent<ToolTipTrigger>().header = buildPanel.build.ToString();
    }
}
[System.Serializable]
public struct BuildAndIcon{
    public CardBuildManager.BuildCardType build;
    public Sprite icon;
}
[System.Serializable]
public struct UpgradeColors{
    public BuildMenuManager.DistanceFromUpgradeEnums distanceFromUpgrade;
    public Sprite sprite;
}

public struct BuildPanel{
    public CardBuildManager.BuildCardType build;
    public GameObject buildPanelObj;
    public TextMeshProUGUI counterText;
}
