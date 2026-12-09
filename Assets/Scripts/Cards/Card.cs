using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Card : ScriptableObject
{
    public CardBuildManager.BuildCardType build;
    public string cardBuildName;
    public string cardName;
    [TextArea, Tooltip("{valueToIncrease}, {currentValue}, {nextValue}")]
    public string cardDescription;
    [TextArea]
    public string cardDescriptionPtBr;
    public float chance;
    public int maxActivations;
    public bool sumToBuildQntCards = true;
    public bool isInfinity = false;
    //public Sprite cardSprite;
    public PreRequisiteCards[] preRequisiteCards;
    
    

    public virtual void Activate(){}
    
    
    public virtual float GetRarity(){
        return chance;
    }
    public virtual bool PreRequisite(){
        return true;
    }
    public virtual bool PreRequisiteCardsCheck(){
        if(preRequisiteCards == null){
            return true;
        }
        else{
            bool valueToReturn = true;
            foreach(PreRequisiteCards preRequisiteCard in preRequisiteCards){
                foreach(CardData cardData in CardManager.instance.cardData){
                    if(preRequisiteCard.card.name == cardData.objName){
                    //if(preRequisiteCard.card.cardName == cardData.cardName){
                        switch (preRequisiteCard.operation)
                            {
                                case PreRequisiteCards.Operation.EqualsTo:
                                    valueToReturn = valueToReturn && cardData.qntActivations == preRequisiteCard.requiredActivations;
                                    break;
                                case PreRequisiteCards.Operation.LessThen:
                                    valueToReturn = valueToReturn && cardData.qntActivations < preRequisiteCard.requiredActivations;
                                    break;
                                case PreRequisiteCards.Operation.MoreThen:
                                    valueToReturn = valueToReturn && cardData.qntActivations > preRequisiteCard.requiredActivations;
                                    break;
                                default:
                                    // Faça algo caso nenhuma das opções seja correspondida
                                    break;
                            }
                    }
                }
            }
            return valueToReturn;
        }
    }
    private string FormatNumber(float value)
    {
        // Se for inteiro (sem parte decimal), mostra sem ".0"
        if (Mathf.Approximately(value % 1f, 0f))
            return ((int)value).ToString();

        // Caso contrário, mostra com 1 casa decimal
        return value.ToString("0.0");

    }

    public virtual string GetCardDescription()
    {
        //LanguageManager languageManager = LanguageManager.instance;
        LanguageManager.Languages currentLanguage = UndestructableGameManager.instance.GetCurrentLanguage();

        string textline;
        switch (currentLanguage)
        {
            case LanguageManager.Languages.English: textline = cardDescription;
                break;
            case LanguageManager.Languages.PortugueseBr: textline = cardDescriptionPtBr;
                break;
            default: return cardDescription;
        }
        for (int i = 0; i < textline.Length; ++i)
        {

            textline = textline.Replace("{valueToIncrease}", FormatNumber(GetAttributeValueToIncrease()));
            textline = textline.Replace("{currentValue}", FormatNumber(GetCurrentAttributeValue()));
            textline = textline.Replace("{nextValue}", FormatNumber(GetAttributeValuePreview()));
            textline = textline.Replace("{reward}", FormatNumber(GetReward()));

        }
        return textline;

    }
    public virtual int GetReward()
    {
        return 0;
    }
    public virtual string GetCardName()
    {
        return cardName;
    }
    
    public virtual string ExtraDescription(){
        return "";
    }
    public virtual int GetMaxActivations(){
        if(isInfinity){
            return int.MaxValue;
        }
        return maxActivations;
    }
    public virtual float GetCurrentAttributeValue()
    {
        return 0;
    }
    public virtual float GetAttributeValueToIncrease()
    {
        return 0;
    }
    public virtual float GetAttributeValuePreview()
    {
        return GetAttributeValueToIncrease() + GetCurrentAttributeValue();
    }

}
[System.Serializable]
public struct PreRequisiteCards{
    public Card card;
    public Operation operation;
    public int requiredActivations;
    public enum Operation{
        EqualsTo,
        LessThen,
        MoreThen
    }
}
