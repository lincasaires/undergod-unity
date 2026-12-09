using System.Collections;
using System.Collections.Generic;
using UnityEngine;


[CreateAssetMenu(fileName = "P_SpikesDmg Card", menuName = "Cards/SoulReaper/P_SpikesDmg")]
public class P_SpikesDmg : SR_AttributeCard
{
    public override ref float GetAttributeToBeIncreased()
    {
        return ref DataManager.instance._playerAttributes.permanentCrystalSpineDmgValue;
    }
}
