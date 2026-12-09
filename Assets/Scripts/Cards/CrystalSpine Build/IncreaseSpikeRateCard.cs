using System.Collections;
using System.Collections.Generic;
using UnityEngine;


[CreateAssetMenu(fileName = "IncreaseSpikeRate Card", menuName = "Cards/CrystalSpine/IncreaseSpikeRateCard")]
public class IncreaseSpikeRateCard : Card
{
    public float cooldownToDecrease = 0.1f;
    public override void Activate()
    {
        //foreach (TurnOnOffCollider colliderAlternator in PlayerManager.instance.spikeColliderAlternators)  //TODO
        //{
        //    colliderAlternator.delay -= cooldownToDecrease;
        //}
        foreach (GameObject spikeColliderHandler in PlayerManager.instance.spikeCollidersHandler)
        {
            // Pega todos os WeaponBase nos filhos
            foreach (WeaponBase spikeCollider in spikeColliderHandler.GetComponentsInChildren<WeaponBase>())
            {
                spikeCollider.cooldown -= cooldownToDecrease;
            }
        }
        DamagePopupPool.instance.PoolMore(20);
    }

    public override float GetCurrentAttributeValue()
    {
        // return PlayerManager.instance.spikeColliderAlternators[0].delay; //TODO
        return 0;
    }
    public override float GetAttributeValueToIncrease()
    {
        return -cooldownToDecrease;
    }
}
