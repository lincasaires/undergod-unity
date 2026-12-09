using System.Collections;
using System.Collections.Generic;
using UnityEngine;


[CreateAssetMenu(fileName = "P_SoulsPerDmgBoss Card", menuName = "Cards/SoulReaper/P_SoulsPerDmgBoss")]
public class P_SoulsPerDmgBoss : SR_AttributeCard
{
    public override void Activate()
    {
        base.Activate();
    }
    public override ref float GetAttributeToBeIncreased()
    {
        return ref DataManager.instance._playerAttributes.soulsPerDmgBoss;
    }
}
