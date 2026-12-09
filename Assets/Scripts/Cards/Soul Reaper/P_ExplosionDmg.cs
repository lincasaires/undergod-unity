using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "P_ExplosionDmg Card", menuName = "Cards/SoulReaper/P_ExplosionDmg")]
public class P_ExplosionDmg : SR_AttributeCard
{
    public override ref float GetAttributeToBeIncreased()
    {
        return ref DataManager.instance._playerAttributes.permanentExplosionDmgValue;
    }
}
