using UnityEngine;
using Unity.Mathematics;

public abstract class WeaponCollisionDetector : MonoBehaviour
{
    public float radius = 8f;
    public float hitCooldown = 0.3f;
    public float updateCooldown = 0.01f;
    protected float nextHitTime;
    protected float nextUpdateTime;
    protected int nearestEnemyID = -1;
    protected EnemySimulationWorld enemyWorld;

    private void Start()
    {
        enemyWorld = EnemySimulationWorld.Instance;
    }
    private void OnEnable()
    {
        nextHitTime = 0;
    }
    void Update()
    {
        if (Time.time < nextUpdateTime || Time.time < nextHitTime)
        {
            return;
        }
        nextUpdateTime = Time.time + updateCooldown;

        float3 p = transform.position;

        nearestEnemyID = EnemySimulationWorld.Instance.GetNearestEnemy(
            new float2(p.x, p.y),
            radius+50f
        );

        if (nearestEnemyID == -1)
        {
            return;
        }

        
        _Update();


    }
        void OnDrawGizmos()
        {
            Gizmos.color = Color.red;

            Gizmos.DrawWireSphere(
                transform.position,
                radius
            );
        }

    protected abstract void _Update();
}