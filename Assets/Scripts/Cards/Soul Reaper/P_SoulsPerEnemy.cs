using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "P_SoulsPerEnemy Card", menuName = "Cards/SoulReaper/P_SoulsPerEnemy")]

public class P_SoulsPerEnemy : SR_AttributeCard
{
    public override void Activate()
    {
        base.Activate();
    }
    public override ref float GetAttributeToBeIncreased()
    {
        return ref DataManager.instance._playerAttributes.soulsPerEnemy;
    }
}
