using System.Collections;
using System.Collections.Generic;
using Unity.Mathematics;
using UnityEngine;

public class WeaponCirclePercentual : MonoBehaviour
{
    [Range(0,1)]
    public float percentDamage = 1f;
    public float radius = 1;
    private void OnEnable()
    {
        Fire();
    }
    
    void Fire()
    {
        Vector3 p = transform.position;
        Vector3 d = transform.right;

        float2 pos = new float2(p.x, p.y);
        EnemySimulationWorld.Instance.RegisterCirclePercent(pos, radius, percentDamage, 1); 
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
