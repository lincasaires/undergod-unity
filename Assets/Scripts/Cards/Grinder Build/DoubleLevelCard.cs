using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "Double Level Card", menuName = "Cards/Grinder/DoubleLevelCard")]
public class DoubleLevelCard : Card
{
    public override void Activate()
    {
        PlayerManager.instance.doubleLevel = true;
    }

    public override float GetRarity()
    {
        return 100f;
    }
}
