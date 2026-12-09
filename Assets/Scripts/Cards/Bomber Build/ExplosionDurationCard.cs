using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "Explosion Duration Card", menuName = "Cards/Bomber/ExplosionDurationCard")]
public class ExplosionDurationCard : Card
{
    [Tooltip("start duration = .5f  max = 1.5f")]
    public float durationToincrease = .2f;
    public override void Activate()
    {
        //ExplosionActivator._emissorCycleCount++;
        //ExplosionActivator._sparksCount-= 3;
        //ExplosionActivator._explosionCount-= 1;
        PlayerManager.instance.explosionDuration += durationToincrease;
        ExplosionPool.instance._explosionMinLifeTime += durationToincrease;
        ExplosionPool.instance._explosionMaxLifeTime += durationToincrease;
        ExplosionPool.instance._smokeMinLifeTime += durationToincrease/2;
        ExplosionPool.instance._smokeMaxLifeTime += durationToincrease/2;
        ExplosionPool.instance._sparksCount -= 2;
        ExplosionPool.instance._sparksCycleCount++;
        //PlayerManager.instance.explosionDuration += durationToincrease;
        //ExplosionActivator._explosionMinLifeTime += durationToincrease;
        //ExplosionActivator._explosionMaxLifeTime += durationToincrease;
        //ExplosionActivator._smokeMinLifeTime += durationToincrease/2;
        //ExplosionActivator._smokeMaxLifeTime += durationToincrease/2;
        //ExplosionActivator._sparksCount -= 2;
        //ExplosionActivator._sparksCycleCount++;
    }

    public override float GetCurrentAttributeValue()
    {
        return PlayerManager.instance.explosionDuration;
    }
    public override float GetAttributeValueToIncrease()
    {
        return durationToincrease;
    }
}
