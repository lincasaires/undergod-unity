using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "CriticalBleed Card", menuName = "Cards/CrystalSpine/CriticalBleedCard")]
public class CriticalBleedCard : Card
{
    public override void Activate()
    {
        PlayerManager.instance.bleedIsCritical = 1;
        PlayerManager.instance.playerSpikesBuildLightObj.SetActive(true) ;
    }
    public override float GetRarity()
    {
        return 100;
    }
}
