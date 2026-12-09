using System.Collections;
using System.Collections.Generic;
using UnityEngine;


[CreateAssetMenu(fileName = "Cross Ultimate Card", menuName = "Cards/FakeProphet/CrossUltimateCard")]
public class CrossUltimate : Card
{
    public override void Activate()
    {
        PlayerManager.instance.crossUltimate = true;
    }
    public override float GetRarity()
    {
        return 100f;
    }
}
