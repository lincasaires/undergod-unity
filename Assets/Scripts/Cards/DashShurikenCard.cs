using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "Dash Shuriken Card", menuName = "Cards/DashShurikenCard")]
public class DashShurikenCard : Card
{
    public bool isStarting = false;
    public float percentageToIncrease;
    public override void Activate()
    {
        if(!isStarting){
            PlayerManager.instance.dashCastPentagramChance += percentageToIncrease/100;
        }
        else{
            PlayerManager.instance.dashStartCastPentagramChance += percentageToIncrease/100;

        }
        ShurikenPool.instance.PoolMore(1);
    }

    public override string ExtraDescription()
    {
        if(!isStarting){
            return "\n(Current chance = " + (PlayerManager.instance.dashCastPentagramChance*100).ToString("F0") + "%)";
        }
        else{
            return "\n(Current chance = " + (PlayerManager.instance.dashStartCastPentagramChance*100).ToString("F0") + "%)";
        }
    }
}
