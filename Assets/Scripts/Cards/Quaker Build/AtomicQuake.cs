using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "Atomic Shock Wave Card", menuName = "Cards/Quaker/AtomicShockWaveCard")]
public class AtomicQuake : Card
{
    public float knockForceToIncrease = 5;
    public override void Activate()
    {
        //PlayerManager.instance.shockWaveMultiDamageEnabled = true;
        PlayerManager.instance.shockWaveKnockBackMultiplier  *= knockForceToIncrease;
    }

    public override float GetCurrentAttributeValue()
    {
        return PlayerManager.instance.shockWaveFrequency;
    }
    public override float GetAttributeValueToIncrease()
    {
        return knockForceToIncrease;
    }

    public override float GetRarity()
    {
        return 100f;
    }
}
