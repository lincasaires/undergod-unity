using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;

public class CardTest : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler
{
    [HideInInspector]public Card card;
    public TextMeshProUGUI buildNameText;
    public TextMeshProUGUI titleText;
    public TextMeshProUGUI descriptionText;
    public TextMeshProUGUI extraDescriptionText;
    public Image cardImageBg;
    public Image cardIconMask;
    public Image cardIcon;

    

    private GameObject uiCardClick;
    public void ButtonPressed(){
        if(CardManager.instance.canTakeACard){
            CardUIAnimation.instance.RestartLeftCardAnimation();

            card.Activate();
            
            uiCardClick = OldSoundManager.Play2DSound(OldSoundManager.Sound.UiClick,OldSoundManager.Volume.EffectVolume, true);
            UpdateCardData();
            if (card.build != CardBuildManager.BuildCardType.SoulReaper && card.build != CardBuildManager.BuildCardType.Quest)
            {
                UpdateBuildData();
                PlayerManager.instance.activatedCards++;

            }

            LeanTween.scale(Game_Manager.instance.cardsPanelGameObject, new Vector3(0, 0 ,0), 0.3f).setEaseInOutSine().setIgnoreTimeScale(true).setOnComplete(DisableParent);
            CardManager.instance.canTakeACard = false;
            if (PlayerManager.instance.activatedCards > CardBuildManager.instance.GetMaxCardsToTake())
            {
                Game_Manager.instance.canOpenCardsMenu = false;
            }
            CardUIAnimation.instance.qntCardsText.text = "x" + (PlayerManager.instance.takenCardsBonus).ToString();
        }

    }
   

    void DisableParent(){
        OldSoundManager.ForceDisableSoundObj(uiCardClick, true);
        if(PlayerManager.instance.takenCardsBonus > 0)
        {
            PlayerManager.instance.takenCardsBonus--;
            CardManager.instance.ShowCards();
        }
        else
        {
            FinishCardRound();

        }
    }

    private static void FinishCardRound()
    {
        CardUIAnimation.instance.qntCardsText.text = "x" + (1).ToString();
        Game_Manager.instance.UnPauseGame();
        Game_Manager.instance.cardsMenuIsActive = false;
        Game_Manager.instance.cardsGameObject.SetActive(false);
        Game_Manager.instance.enemiesWhereObliterated = false;
    }

    void UpdateCardData(){

        for (int i = 0; i < CardManager.instance.cardData.Count; i++)
        {
            if (CardManager.instance.cardData[i].objName == card.name)
            //if (CardManager.instance.cardData[i].cardName == card.GetCardName())
            {
                
                CardData cardData = CardManager.instance.cardData[i];
                cardData.maxActivations--;
                cardData.qntActivations++;
                CardManager.instance.cardData[i] = cardData;
            }
        }
    }
    void UpdateBuildData(){
        foreach(CardBuilds build in CardManager.instance.cardBuilds){
            if(card.build == build.build){
                int index = System.Array.IndexOf(CardManager.instance.cardBuilds,build);
                if(card.sumToBuildQntCards){
                    CardManager.instance.cardBuilds[index].qntCards--;
                }
                CardManager.instance.cardBuilds[index].qntActivations++;
                CardManager.instance.cardBuilds[index].buildRarity = 100;
                BuildMenuManager.instance.UpdateBuildPanel(CardManager.instance.cardBuilds[index].build, CardManager.instance.cardBuilds[index].qntActivations, CardManager.instance.cardBuilds[index].qntCards);

            }
            
        }
    }
    

    public void EnableCard(){
        buildNameText.text = card.cardBuildName;
        titleText.text = card.GetCardName();
        descriptionText.text = card.GetCardDescription();
        cardIcon.sprite = CardManager.instance.GetBuildCardIcon(card.build);
        //cardIcon.sprite = card.cardSprite;
        extraDescriptionText.text = "";//card.ExtraDescription();
        LoadCardImage();
      
    }

    
    public void LoadCardImage(){
        foreach(CardByRarityManager cardByRarity in CardManager.instance.cardByRarity){
            if(card.chance >= cardByRarity.minRarityFactor && card.chance <= cardByRarity.maxRarityFactor){
                cardImageBg.sprite = cardByRarity.cardBgSprite;
                cardIconMask.color = cardByRarity.iconColor;
                buildNameText.color = cardByRarity.nameTextColor;
                titleText.color = cardByRarity.descriptionTextColor;
                descriptionText.color = cardByRarity.descriptionTextColor;
                extraDescriptionText.color = cardByRarity.extraDescriptionTextColor;
            }
        }
    }

    
    private GameObject soundObj;
    public void OnPointerEnter(PointerEventData eventData)
    {
        soundObj = OldSoundManager.Play2DSound(OldSoundManager.Sound.UiPointerAbove,OldSoundManager.Volume.GeneralVolume, false);
        LeanTween.scale(gameObject, new Vector3(1.05f, 1.05f ,1.05f), 0.1f).setEaseInOutSine().setIgnoreTimeScale(true);
    }

    public void OnPointerExit(PointerEventData eventData)
    {
        OldSoundManager.ForceDisableSoundObj(soundObj, true);
        LeanTween.scale(gameObject, new Vector3(1f, 1f ,1f), 0.1f).setEaseInOutSine().setIgnoreTimeScale(true);
    }
}

