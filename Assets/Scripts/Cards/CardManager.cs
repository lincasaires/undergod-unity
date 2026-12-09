using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;

public class CardManager : MonoBehaviour
{
    public static CardManager instance;
    [HideInInspector]public List<int> activeCardsList = new List<int>();
    [HideInInspector]public List<CardBuildManager.BuildCardType> activeBuildCardsList = new List<CardBuildManager.BuildCardType>();
    [HideInInspector]public bool canTakeACard;
    public List<CardData> cardData = new List<CardData>();
    //private List<Card> cards;
    public CardBuilds[] cardBuilds;
    public GameObject[] cardObj;
    public Sprite[] cardBgSprites;
    public CardByRarityManager[] cardByRarity;
    public TextMeshProUGUI rerollButtonText;
    //public BuildCardTypeLimit[] buildCardTypeLimits;

    public enum Rarity{
        VeryCommon,
        Common,
        Rare,
        UltraRare,
        OverwhelminglyRare,
    }
    

    void Awake(){
        if (instance == null){
            instance = this;
        }
        FillCardData();
    }
    private GameObject uiCardPopupSoundObj;
    private void OnEnable() {
        ShowCards();
    }

    public Sprite GetBuildCardIcon(CardBuildManager.BuildCardType buildType)
    {
        foreach (CardBuilds cardBuild in CardManager.instance.cardBuilds)
        {
            if (cardBuild.build == buildType)
            {
                return cardBuild.buildImage;
            }
        }
        return null;
    }

    public void ShowCards()
    {
        OldSoundManager.ForceDisableSoundObj(uiCardPopupSoundObj, true);
        OldSoundManager.PauseOrPlaySounds(true);
        uiCardPopupSoundObj = OldSoundManager.Play2DSound(OldSoundManager.Sound.UiCardPopup, OldSoundManager.Volume.EffectVolume, false);
        LeanTween.scale(gameObject, new Vector3(0.6f, 0.6f, 0.6f), 1f).setEaseInOutSine().setIgnoreTimeScale(true).setOnComplete(CanClickAndReroll);
        activeCardsList.Clear();
        activeBuildCardsList.Clear();
        UpdateRerollText();
        RollCards();
    }

    private void OnDisable() {
        if(PlayerManager.instance.takenCardsBonus <= 0 && Game_Manager.instance.cardsTimer > 0)
            OldSoundManager.PauseOrPlaySounds(false);
    }
    private void EnablecardsClick()
    {
        canTakeACard = true;
    }
    
    int rdnCardIndex;
    private void RollCards(){
        foreach(GameObject _cardObj in cardObj){
            _cardObj.GetComponent<CardTest>().card = null;
            while(_cardObj.GetComponent<CardTest>().card == null){
                _cardObj.GetComponent<CardTest>().card = ChooseByRarity();
            }
            _cardObj.GetComponent<CardTest>().EnableCard();  
        }
    }
  
    private Card ChooseByRarity()
    {
        int rdnBuildIndex = Random.Range(0, cardBuilds.Length);
        float buildRarity = cardBuilds[rdnBuildIndex].buildRarity/100;
        
        float buildLevel = cardBuilds[rdnBuildIndex].buildLevel;
        if(!activeBuildCardsList.Contains(cardBuilds[rdnBuildIndex].build)&& Random.value <= buildRarity && PlayerManager.instance.playerAttributes.playerLvl >= buildLevel){
            int rdnCardIndex = Random.Range(0, cardBuilds[rdnBuildIndex].cards.Length);
            float cardRarity = cardBuilds[rdnBuildIndex].cards[rdnCardIndex].GetRarity()/100;//cardData[rdnCardIndex].rarity/100;
            int maxActivations = cardData.Find(element => element.objName == cardBuilds[rdnBuildIndex].cards[rdnCardIndex].name).maxActivations;

            if(Random.value <= cardRarity && maxActivations > 0 
                && cardBuilds[rdnBuildIndex].cards[rdnCardIndex].PreRequisite() 
                && cardBuilds[rdnBuildIndex].cards[rdnCardIndex].PreRequisiteCardsCheck())
            {
                activeBuildCardsList.Add(cardBuilds[rdnBuildIndex].build);
                activeCardsList.Add(rdnCardIndex);
                return cardBuilds[rdnBuildIndex].cards[rdnCardIndex];
            }
        }
        return null;      
    }

    void FillCardData(){
        int index = 0;
        foreach(CardBuilds build in cardBuilds){
            //CardBuildManager.instance.qntBuildsLeft++;
            foreach(Card card in build.cards){

                card.build = build.build;
                Game_Manager.instance.totalCards += card.GetMaxActivations();
                
                if(card.sumToBuildQntCards){
                    cardBuilds[index].qntCards += card.GetMaxActivations();

                }
                //if (card.ReturnRarity() <= 0)
                //{
                //    Debug.Log("Build 0: " + card.cardBuildName + " " + card.cardBuildName);
                //}

                cardData.Add(new CardData{
                    cardName = card.GetCardName(),
                    objName = card.name,
                    rarity = card.GetRarity(),
                    maxActivations = card.GetMaxActivations(),
                    cardDescription = card.cardDescription
                });
            }
            index++;
        }
               
    }
    
    GameObject rerollClickSound;
    bool canClickReroll = false;
    public void Reroll(){
        if(canClickReroll && PlayerManager.instance.rerollQnt>0){
            PlayerManager.instance.IncreaseRerollsQnt(-1);
            UpdateRerollText();
            canClickReroll = false;
            rerollClickSound = OldSoundManager.Play2DSound(OldSoundManager.Sound.UiClick,OldSoundManager.Volume.EffectVolume, true);
            activeBuildCardsList.Clear();
            activeCardsList.Clear();
            RollCards();
            StartCoroutine(ResetRerollClickCoroutine(.2f));
        }
    }

    public void UpdateRerollText(){
        rerollButtonText.text = PlayerManager.instance.rerollQnt.ToString();
    }

    void CanClickAndReroll(){
        canClickReroll = true;
        canTakeACard = true;
    }
    private IEnumerator ResetRerollClickCoroutine(float delay){
        yield return new WaitForSecondsRealtime(delay);
        OldSoundManager.ForceDisableSoundObj(rerollClickSound, false);
        canClickReroll = true;
    }
    
    
}

public struct CardData{
    public string cardName;
    public string objName;
    public float rarity;
    public int maxActivations;
    public int qntActivations;
    public string cardDescription;
}

[System.Serializable]
public struct CardByRarityManager
{
    public CardManager.Rarity rarity;
    public float minRarityFactor;
    public float maxRarityFactor;
    public Sprite cardBgSprite;
    public Color nameTextColor;
    public Color descriptionTextColor;
    public Color extraDescriptionTextColor;
    public Color iconColor;
}

[System.Serializable]
public struct BuildCardTypeLimit
{
    public CardBuildManager.BuildCardType buildCardType;
    public int max;
    public int current;

}
