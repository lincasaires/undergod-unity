using System.Collections;
using System.Collections.Generic;
using Unity.Mathematics;
using UnityEngine;

public class BossPushCircle : MonoBehaviour
{
    public float pushFrequency = 0.1f;
    public float knockBackMultiplier = 1f;
    public float knockBackMultiplierOverTime = 1f;
    public float radius = 10f;

    private float pushCountdown = .1f;
    private void FixedUpdate()
    {
        pushCountdown -= Time.deltaTime;
        if (pushCountdown < 0)
        {
            Push();
        }
        knockBackMultiplierOverTime = PlayerManager.GetTimeAlive() / 600;
        float maxKnockValue = 10 + EnemySpawner.Instance.biggerEnemyIndexSelected; 
        knockBackMultiplierOverTime = knockBackMultiplierOverTime > maxKnockValue ? maxKnockValue : knockBackMultiplierOverTime;
    }
    protected void Push()
    {
        Vector3 p = transform.position;

        float2 pos = new float2(p.x, p.y);
        
        EnemySimulationWorld.Instance.RegisterPushCircle(pos, radius, pos, (knockBackMultiplier + knockBackMultiplierOverTime));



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
