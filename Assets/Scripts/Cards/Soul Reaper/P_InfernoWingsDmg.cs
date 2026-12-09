using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "P_InfernoWingsDmg Card", menuName = "Cards/SoulReaper/P_InfernoWingsDmg")]
public class P_InfernoWingsDmg : SR_AttributeCard
{
    public override ref float GetAttributeToBeIncreased()
    {
        return ref DataManager.instance._playerAttributes.permanentInfernoWingsDmgValue;
    }
}
