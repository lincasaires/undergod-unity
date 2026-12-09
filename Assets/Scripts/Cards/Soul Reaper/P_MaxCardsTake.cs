using System.Collections;
using System.Collections.Generic;
using UnityEngine;


[CreateAssetMenu(fileName = "P_MaxCardsTake Card", menuName = "Cards/SoulReaper/P_MaxCardsTake")]
public class P_MaxCardsTake : SR_AttributeCard
{
    
    public override ref float GetAttributeToBeIncreased()
    {
        return ref DataManager.instance._playerAttributes.permanentMaxCardTakeValue;
    }

   
}
