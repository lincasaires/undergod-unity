using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class LifeBarManager : MonoBehaviour
{
    public static LifeBarManager instance;
    [SerializeField] private Image lifeBarImg;
    public GameObject lifeBarBg;
    [SerializeField] private GameObject barrierBarParent;
    [SerializeField] private GameObject barrierBarPrefab;
    [SerializeField] private TextMeshProUGUI secondChanceBarText;
    [SerializeField] private Image invulnerableBarImg;
    [SerializeField] private Image berserkBarImg;
    private Vector3 lifeBarBgOriginalScale;
    private Image lifeBarBgImage;
    private Color lifeBarBgOriginalColor;
    public float inicialHp;
    public float inicialReceiveDmgCooldown;
    public float inicialBerserkTime = 1f;
    public float berserkTimeCountdown = 0;
    public float animateLifeBarTimeCountdown = 0;
    private int currentLean = 0;
    void Awake(){
        if (instance == null){
            instance = this;
        }
    }

    private void Start() {
        inicialHp = PlayerManager.instance.playerAttributes.Health;

        lifeBarBgOriginalScale = lifeBarBg.transform.localScale;
        lifeBarBgImage = lifeBarBg.GetComponent<Image>();
        lifeBarBgOriginalColor = lifeBarBgImage.color;
        invulnerableBarImg.fillAmount = 0;
        berserkBarImg.fillAmount = 0;
    }
    private void FixedUpdate()
    {
        animateLifeBarTimeCountdown += Time.deltaTime;
        UpdateInvulnerableBar(false);
        UpdateBerserkerBar();
    }
    private void LateUpdate()
    {
        UpdateSecondChanceText();
    }

    private void UpdateSecondChanceText()
    {
        if (PlayerManager.instance.secondChancePercentage <= 0 || PlayerManager.instance.isBerserkMode)
        {
            secondChanceBarText.text = "";
            secondChanceBarText.gameObject.SetActive(false);
        }
        else
        {
            secondChanceBarText.gameObject.SetActive(true);
            secondChanceBarText.text = PlayerManager.instance.secondChancePercentage + "%";
        }
    }

    public void UpdateLifeBar(bool isTakingDamage){
        lifeBarImg.fillAmount = 1;
        lifeBarImg.fillAmount -= 1 - Game_Manager.instance.playerCurrentHp/inicialHp;
        if (animateLifeBarTimeCountdown >= 0.5f)
        {
            animateLifeBarTimeCountdown = 0;
            if(isTakingDamage)
                LeanLifeBarBg(Color.red);
            else
                LeanLifeBarBg(Color.green);

        }
        EnemyGlobals.instance.SetRespawnDistance();
    }
    public void UpdateBerserkerBar(){
        if (PlayerManager.instance.isBerserkMode)
        {
            berserkBarImg.fillAmount = 1;
            berserkBarImg.fillAmount -= 1 - PlayerManager.instance.berserkTimeCountdown/inicialBerserkTime;


        }
        
    }
    public void UpdateBarrierBar(int qntToInstantiate)
    {
        if (qntToInstantiate < 0)
        {
            for (int i = 0; i < Mathf.Abs(qntToInstantiate); i++)
            {
                Destroy(barrierBarParent.transform.GetChild(0).gameObject);

            }
        }
        else
        {
            for (int i = 0; i < qntToInstantiate; i++)
            {
                Instantiate(barrierBarPrefab, barrierBarParent.transform);
            }
        }
    }

    public void CleanBarrierBar()
    {
        foreach (GameObject barrier in barrierBarParent.transform)
        {
            Destroy(barrier);
        }
    }
    
    public void UpdateInvulnerableBar(bool resetDivisor){

        if (resetDivisor)
        {
            inicialReceiveDmgCooldown = PlayerManager.instance.receiveDmgCooldown;
        }
        if (!PlayerManager.instance.isBerserkMode)
        {
            invulnerableBarImg.fillAmount = 1;
            invulnerableBarImg.fillAmount -= 1 - PlayerManager.instance.receiveDmgCooldown/inicialReceiveDmgCooldown;

        }
        else
        {
            invulnerableBarImg.fillAmount = 0;

        }
        
    }

    private void LeanLifeBarBg(Color color){
        try
        {
            LeanTween.cancel(gameObject);
            LeanTween.cancel(currentLean);
            currentLean = LeanTween.scaleY(lifeBarBg, lifeBarBgOriginalScale.y * 1.2f, 0.1f)
                                    .setEaseInOutSine()
                                    .setIgnoreTimeScale(true)
                                    .setOnComplete(UnleanLifeBarBg)
                                    .id;

            ChangeLifeBarBgColor(color);
        }
        catch (System.Exception ex)
        {
            Debug.LogError("Ocorreu um erro ao tentar animar a barra de vida: " + ex.Message);
            throw new System.Exception("Erro: " + ex.Message, ex);
        }

    }
    private void UnleanLifeBarBg(){
        LeanTween.cancel(currentLean);
        currentLean = LeanTween.scaleY(lifeBarBg, lifeBarBgOriginalScale.y,0.1f).setEaseInOutSine().setIgnoreTimeScale(true).id;
        ChangeLifeBarBgColor(lifeBarBgOriginalColor);
    }
    private void ChangeLifeBarBgColor(Color color){
        //lifeBarBg.GetComponent<Image>().color = color;
        LeanTween.value(lifeBarBg, UpdateColor, lifeBarBgImage.color, color, 0.1f).setIgnoreTimeScale(true);
    }
    private void UpdateColor(Color color)
    {
        lifeBarBgImage.color = color;
    }
}
