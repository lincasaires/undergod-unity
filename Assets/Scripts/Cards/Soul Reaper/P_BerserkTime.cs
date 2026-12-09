using System.Collections;
using System.Collections.Generic;
using UnityEngine;


[CreateAssetMenu(fileName = "P_BerserkTime Card", menuName = "Cards/SoulReaper/P_BerserkTime")]
public class P_BerserkTime : SR_AttributeCard
{
    public override void Activate()
    {
        base.Activate();
        //PlayerManager.instance.IncreaseBerserkTime(valueToIncrease);
    }
    public override ref float GetAttributeToBeIncreased()
    {
        return ref DataManager.instance._playerAttributes.permanentBerserkTimeValue;
    }
}
