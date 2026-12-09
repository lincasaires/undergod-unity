using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "Missile Card", menuName = "Cards/Bomber/MissileCard")]
public class MissileCard : Card
{
    public int qntToIncrease;

    public override void Activate()
    {
        PlayerManager.instance.numOfExtraMissiles += qntToIncrease;
        MissilePool.instance.PoolMore(2);
    }

    public override bool PreRequisite()
    {
        return PlayerManager.instance.missileShooter.activeSelf;
    }
    public override string ExtraDescription()
    {
        return "Current = " + (PlayerManager.instance.numOfExtraMissiles+1) + " rounds";
    }
}
