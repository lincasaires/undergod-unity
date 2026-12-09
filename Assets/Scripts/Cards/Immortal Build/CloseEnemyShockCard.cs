using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "Repulse Card", menuName = "Cards/Immortal/RepulseCard")]
public class CloseEnemyShockCard : Card
{
    public float percentageToIncrease;
    public override void Activate()
    {
        PlayerManager.instance.shockWaveEnemyCloseChance += percentageToIncrease/100;
    }
    public override string ExtraDescription()
    {
        return "\n(Current chance = " + (PlayerManager.instance.shockWaveEnemyCloseChance*100).ToString("F0") + "%)";
    }
}
