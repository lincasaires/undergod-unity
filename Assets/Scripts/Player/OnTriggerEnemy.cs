using System.Collections;
using System.Collections.Generic;
using Unity.Mathematics;
using UnityEngine;
using UnityEngine.Events;

public class OnTriggerEnemy : WeaponCollisionDetector
{

    [Header("Callback")]
    public IntEvent onTriggerEnemyHit;

    protected override void _Update()
    {
        float2 enemyPos = enemyWorld.positions[nearestEnemyID];
        float enemySize = enemyWorld.occupyingSpaces[nearestEnemyID];

        float2 transformPos = new float2(
            transform.position.x,
            transform.position.y
        );

        //float distSq = math.lengthsq(enemyPos - transformPos);

        //float radiusSq = radius * radius;

        //if (distSq > radiusSq)
        //    return;

        float distSq = math.lengthsq(enemyPos - transformPos);

        float totalRadius = radius + enemySize;

        float radiusSq = totalRadius * totalRadius;

        if (distSq > radiusSq)
            return;

        if (onTriggerEnemyHit == null)
        {
            return;
        }
        onTriggerEnemyHit?.Invoke(nearestEnemyID);



        nextHitTime = Time.time + hitCooldown;

        
    }
}
