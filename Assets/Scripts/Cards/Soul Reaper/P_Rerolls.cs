using System.Collections;
using System.Collections.Generic;
using UnityEngine;


[CreateAssetMenu(fileName = "P_Rerolls Card", menuName = "Cards/SoulReaper/P_Rerolls")]
public class P_Rerolls : SR_AttributeCard
{
    public override void Activate()
    {
        base.Activate();
        //PlayerManager.instance.IncreaseRerollsQnt(valueToIncrease);
    }
    public override ref float GetAttributeToBeIncreased()
    {
        return ref DataManager.instance._playerAttributes.permanentRerollsValue;
    }
}
