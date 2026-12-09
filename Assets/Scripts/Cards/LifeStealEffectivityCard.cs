using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "Life Steal Effectivity Card", menuName = "Cards/LifeStealEffectivityCard")]
public class LifeStealEffectivityCard : Card
{
    public int valueToIncrease = 1;
    public override void Activate()
    {
        PlayerManager.instance.lifeStealEffectivity += valueToIncrease;
    }

    public override bool PreRequisite()
    {
        if(PlayerManager.instance.lifeStealChance <= 0){
            return false;
        }
        return base.PreRequisite();
    }

    public override float GetRarity()
    {
        return Game_Manager.instance.overWhelmingCardsRarity.lifeStealEffectivityCardRarity/1000;
    }
}
