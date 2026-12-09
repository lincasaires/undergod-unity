using System.Collections;
using System.Collections.Generic;
using UnityEngine;


[CreateAssetMenu(fileName = "P_HealthMultiplier Card", menuName = "Cards/SoulReaper/P_HealthMultiplier")]
public class P_HealthMultiplier : SR_AttributeCard
{
    
    public override ref float GetAttributeToBeIncreased()
    {
        return ref DataManager.instance._playerAttributes.permanentHealthMultiplier;
    }
}
