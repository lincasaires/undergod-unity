using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class CardBuildManager : MonoBehaviour
{
    public static CardBuildManager instance;
    //public int qntBuildsLeft = 0;
   // public const int MinQntBuilds = 3;
    public const int MaxCardsActivated = 100;
    public const int MaxCardsToInstantiate = 50;
    
    public enum BuildCardType{
        None,
        Bomber,
        Quaker,
        Might,
        RazorMaster,
        Berserker,
        SharpShooter,
        Grinder,
        PhotonBlaster,
        Immortal,
        BladeBorn,
        StormBringer,
        Resilient,
        Renewer,
        SwordMaster,
        Pentamancer,
        InfernoWings,
        Vampire,
        CrystalSpine,
        SoulReaper,
        Obliterator,
        SpiderGoat,
        FakeProphet,
        Quest,
        Bosonizer,

    }
    private void Awake() {
        if(instance == null){
            instance = this;
        }
    }

    public int GetMaxCardsToTake()
    {
        return 999;
       //return MaxCardsActivated + (int)DataManager.instance._playerAttributes.permanentMaxCardTakeValue;
    }
    public int GetMaxCardsToInstantiate()
    {
       return MaxCardsToInstantiate + (int)DataManager.instance._playerAttributes.permanentMaxCardSpawnValue;
    }


}
[System.Serializable]
public struct CardBuilds{
    public CardBuildManager.BuildCardType build;
    public float buildRarity;
    public float buildLevel;
    public Sprite buildImage;
    public Card[] cards;
    public int qntCards;
    public int qntActivations;
}
