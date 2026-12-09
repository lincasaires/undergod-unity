using Unity.Mathematics;
using UnityEngine;

public class TakeDamageCollider : WeaponCollisionDetector
{
    

    

    protected override void _Update()
    {
        if (UndestructableGameManager.instance.immortalPlayer)
            return;

        float2 enemyPos = EnemySimulationWorld.Instance.positions[nearestEnemyID];

        float2 playerPos = new float2(
            transform.position.x,
            transform.position.y
        );

        float distSq = math.lengthsq(enemyPos - playerPos);

        float radiusSq = radius * radius;

        if (distSq > radiusSq)
            return;


        nextHitTime = Time.time + hitCooldown;

        float damage =
            EnemySimulationWorld.Instance.damages[nearestEnemyID];

        PlayerManager.instance.TakeDamageFunction(damage);
    }

    
}