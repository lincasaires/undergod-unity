using System.Collections;
using System.Collections.Generic;
using UnityEngine;


[CreateAssetMenu(fileName = "P_QuakeDmg Card", menuName = "Cards/SoulReaper/P_QuakeDmg")]
public class P_QuakeDmg : SR_AttributeCard
{
    public override ref float GetAttributeToBeIncreased()
    {
        return ref DataManager.instance._playerAttributes.permanentQuakeDmgValue;
    }
}
