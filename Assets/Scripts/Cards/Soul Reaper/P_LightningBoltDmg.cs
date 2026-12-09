using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "P_LightningBoltDmg Card", menuName = "Cards/SoulReaper/P_LightningBoltDmg")]
public class P_LightningBoltDmg : SR_AttributeCard
{

    public override ref float GetAttributeToBeIncreased()
    {
        return ref DataManager.instance._playerAttributes.permanentLightningBoltDmgValue;
    }
}
