using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "P_BleedingDmg Card", menuName = "Cards/SoulReaper/P_BleedingDmg")]
public class P_BleedingDmg : SR_AttributeCard
{
    public override ref float GetAttributeToBeIncreased()
    {
        return ref DataManager.instance._playerAttributes.permanentBleedingDmgValue;
    }
}
