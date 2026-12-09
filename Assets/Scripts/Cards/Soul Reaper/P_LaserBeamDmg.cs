using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "P_LaserBeamDmg Card", menuName = "Cards/SoulReaper/P_LaserBeamDmg")]
public class P_LaserBeamDmg : SR_AttributeCard
{
    public override ref float GetAttributeToBeIncreased()
    {
        return ref DataManager.instance._playerAttributes.permanentLaserBeamDmgValue;
    }
}
