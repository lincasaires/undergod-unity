using System.Collections;
using System.Collections.Generic;
using UnityEngine;


[CreateAssetMenu(fileName = "P_PentagramDmg Card", menuName = "Cards/SoulReaper/P_PentagramDmg")]
public class P_PentagramDmg : SR_AttributeCard
{
    public override ref float GetAttributeToBeIncreased()
    {
        return ref DataManager.instance._playerAttributes.permanentPentagramDmgValue;
    }
}
