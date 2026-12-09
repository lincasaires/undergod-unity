using UnityEngine;
using Unity.Mathematics;

public class WeaponCircle : WeaponBase
{
    public float knockBackMultiplier = 1f;
    protected override void Fire()
    {
        Vector3 p = transform.position;

        float2 pos = new float2(p.x, p.y);
        if (customKnockBackOrigin != null)
        {
            float2 knockBackCenter = new float2(customKnockBackOrigin.position.x, customKnockBackOrigin.position.y) + customKnockBackOriginOffset;
            EnemySimulationWorld.Instance.RegisterCircle(pos,radius,damage,knockBackCenter, knockBackMultiplier);

        }
        else
        {
            EnemySimulationWorld.Instance.RegisterCircle(pos,radius,damage, knockBackMultiplier);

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