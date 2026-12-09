using System.Collections;
using System.Collections.Generic;
using UnityEngine;


[CreateAssetMenu(fileName = "P_SwordDmg Card", menuName = "Cards/SoulReaper/P_SwordDmg")]
public class P_SwordDmg : SR_AttributeCard
{
    public override void Activate()
    {
        base.Activate();
        //PlayerManager.instance.IncreaseSwordDamage(valueToIncrease);
    }
    public override ref float GetAttributeToBeIncreased()
    {
        return ref DataManager.instance._playerAttributes.permanentSwordDmgValue;
    }
}
