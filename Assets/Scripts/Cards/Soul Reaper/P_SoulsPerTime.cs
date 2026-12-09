using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "P_SoulsPerTime Card", menuName = "Cards/SoulReaper/P_SoulsPerTime")]
public class P_SoulsPerTime : SR_AttributeCard
{
    public override void Activate()
    {
        base.Activate();
    }
    public override ref float GetAttributeToBeIncreased()
    {
        return ref DataManager.instance._playerAttributes.soulsPerTime;
    }
}
