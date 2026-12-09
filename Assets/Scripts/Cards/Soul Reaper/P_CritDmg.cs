using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "P_CritDmg Card", menuName = "Cards/SoulReaper/P_CritDmg")]
public class P_CritDmg : SR_AttributeCard
{
    public override void Activate()
    {
        base.Activate();
        //PlayerManager.instance.IncreaseCritDamage(valueToIncrease);
    }
    public override ref float GetAttributeToBeIncreased()
    {
        return ref DataManager.instance._playerAttributes.permanentCritDmgValue;
    }
}
