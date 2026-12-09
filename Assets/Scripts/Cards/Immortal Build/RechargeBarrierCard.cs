using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "Recharge Barrier Card", menuName = "Cards/Immortal/RechargeBarrierCard")]
public class RechargeBarrierCard : Card
{
    public override void Activate()
    {
        PlayerManager.instance.canRechargeBarrier = true;
    }

    public override float GetRarity()
    {
        return 100f;
    }
}
