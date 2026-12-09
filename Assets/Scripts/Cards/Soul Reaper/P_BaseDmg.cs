using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "P_BaseDmg Card", menuName = "Cards/SoulReaper/P_BaseDmg")]

public class P_BaseDmg : SR_AttributeCard
{

    public override void Activate()
    {
        base.Activate();
        //PlayerManager.instance.IncreaseBaseDamage(valueToIncrease);
    }

    
    public override ref float GetAttributeToBeIncreased()
    {
        return ref DataManager.instance._playerAttributes.permanentDmgValue;
    }



}
