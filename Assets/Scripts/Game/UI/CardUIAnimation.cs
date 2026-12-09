using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;
using UnityEngine.UI;

public class CardUIAnimation : MonoBehaviour
{
    public static CardUIAnimation instance;
    public GameObject cardObj;
    public TextMeshProUGUI timerText;
    public TextMeshProUGUI qntCardsText;
    public float scaleAmount = 0.2f;

    // public LTDescr tweenScaler;
    // public LTDescr tweenRotator;

    void Awake(){
        if (instance == null){
            instance = this;
        }
    }
    private void LateUpdate() {
        if(!Game_Manager.instance.canOpenCardsMenu){
            cardObj.SetActive(false);
        }
    }

    private void Start() {
        ScaleLeftCard();
    }
    

    public void ScaleLeftCard()
    {
        LeanTween.scale(cardObj, new Vector3(1,1,1) * scaleAmount, 1f).setEaseInOutSine().setLoopPingPong().setDelay(Game_Manager.instance.cardsCooldown-4f);
    }

    public void RestartLeftCardAnimation(){
        LeanTween.cancel(cardObj);
        LeanTween.scale(cardObj, new Vector3(1,1,1), 1f).setEaseInOutSine();
        ScaleLeftCard();
    }

    
}
