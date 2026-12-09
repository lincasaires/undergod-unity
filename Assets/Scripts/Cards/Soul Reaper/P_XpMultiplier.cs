using System.Collections;
using System.Collections.Generic;
using UnityEngine;


[CreateAssetMenu(fileName = "P_XpMultiplier Card", menuName = "Cards/SoulReaper/P_XpMultiplier")]
public class P_XpMultiplier : SR_AttributeCard
{

    public override void Activate()
    {
        base.Activate();
        //PlayerManager.instance.IncreaseXpMultiplier(valueToIncrease);
    }
    public override ref float GetAttributeToBeIncreased()
    {
        return ref DataManager.instance._playerAttributes.permanentXpMultiplierValue;
    }

   
}
