using Unity.Collections;
using Unity.Mathematics;
using UnityEngine;
using UnityEngine.Events;

[System.Serializable]
public class IntEvent : UnityEvent<int> { }

public class WeaponAllCollisionDetector : WeaponCollisionDetector
{
    [Header("Callback")]
    public IntEvent onEnemyDetected; // configurável no inspector
    private EnemySimulationWorld world;


    NativeList<int> hits;

    void OnEnable()
    {
        hits = new NativeList<int>(16, Allocator.Persistent);
        world = EnemySimulationWorld.Instance;
    }

    void OnDisable()
    {
        if (hits.IsCreated)
            hits.Dispose();
    }

    protected override void _Update()
    {
        float3 p = transform.position;
        float2 pos = new float2(p.x, p.y);

        int count = world.GetEnemiesInRadius(pos, radius, hits);

        for (int i = 0; i < count; i++)
        {
            onEnemyDetected?.Invoke(hits[i]);
        }
    }

    void OnDrawGizmos()
    {
        Gizmos.color = Color.red;

        Gizmos.DrawWireSphere(
            transform.position,
            radius
        );
    }
}