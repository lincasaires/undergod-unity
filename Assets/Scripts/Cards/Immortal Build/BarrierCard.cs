using System.Collections;
using System.Collections.Generic;
using UnityEngine;
[CreateAssetMenu(fileName = "Barrier Card", menuName = "Cards/Immortal/BarrierCard")]

public class BarrierCard : Card
{
    public int barrierQnt;
    public override void Activate()
    {
        PlayerManager.instance.barrier += barrierQnt;
        for (int i = 0; i < barrierQnt; i++)
        {
            PlayerEffectManager.instance.AddBarrier();
        }
        LifeBarManager.instance.UpdateBarrierBar(barrierQnt);
        //ExtraInfoManager.instance.UpdateGuardianAngelText();
    }
   
    public override bool PreRequisite()
    {
        return PlayerManager.instance.barrier <= 3;
    }

    public override float GetCurrentAttributeValue()
    {
        return PlayerManager.instance.barrier;
    }
    public override float GetAttributeValueToIncrease()
    {
        return barrierQnt;
    }

}
