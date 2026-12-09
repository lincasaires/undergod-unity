using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public abstract class SoulReaperCard : Card
{

    public int baseSoulCost = 1000;
    public Sprite cardImage;
    public Material cardMaterial;


    public SoulReaperCard()
    {
        build = CardBuildManager.BuildCardType.SoulReaper;
        cardBuildName = "Soul Reaper";
        chance = 4;
        maxActivations = 1000;
        sumToBuildQntCards = false;
        isInfinity = true;
        baseSoulCost = 100;
    }

    public override void Activate()
    {
        SpendSouls(GetSoulCost());


    }
    public virtual void SpendSouls(int value)
    {
        UndestructableGameManager.instance.AddPlayerSouls(-value);
        DataManager.instance._playerAttributes.souls = UndestructableGameManager.instance.GetPlayerSouls();
    }

    public virtual int GetSoulCost()
    {
        return baseSoulCost;
    }
    public virtual int GetCurrentActivations()
    {
        return 0;
    }



    public override bool PreRequisite()
    {
        return true;//DataManager.instance._playerAttributes.souls >= GetSoulCost();
    }

    public override string GetCardDescription()
    {
        string textline = base.GetCardDescription() + GetPriceText();

        return textline;
    }

    public virtual string GetPriceText()
    {
        LanguageManager.Languages currentLanguage = UndestructableGameManager.instance.GetCurrentLanguage();
        string resultString = "\n\n ";
        switch (currentLanguage)
        {
            case LanguageManager.Languages.English:
                resultString += "Price: "; break;
            //return "\n\n Price: " + GetSoulCost() + "/" + DataManager.instance._playerAttributes.souls + " Souls";
            case LanguageManager.Languages.PortugueseBr:
                resultString += "Preço: "; break;
            //return "\n\n Preço: " + GetSoulCost() + "/" + DataManager.instance._playerAttributes.souls + " Souls";
            default:
                resultString += "Price: "; break;
                //return "\n\n Price: " + GetSoulCost() + "/" + DataManager.instance._playerAttributes.souls + " Souls";
        }
        resultString += GetSoulCost() + "/" + DataManager.instance._playerAttributes.souls + " Souls";
        
        return resultString;

    }
}
