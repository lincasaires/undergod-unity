using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "P_SoulsPerLevel Card", menuName = "Cards/SoulReaper/P_SoulsPerLevel")]

public class P_SoulsPerLevel : SR_AttributeCard
{
    public override void Activate()
    {
        base.Activate();
        //PlayerManager.instance.IncreaseCritDamage(valueToIncrease);
    }
    public override ref float GetAttributeToBeIncreased()
    {
        return ref DataManager.instance._playerAttributes.soulsPerLevel;
    }
}
