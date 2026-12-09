using UnityEngine;
using Unity.Mathematics;

public class WeaponCapsule : WeaponBase
{
    public float length = 6f;
    public float knockbackMultiplier = 1f;

    protected override void Fire()
    {
        Vector3 p = transform.position;
        Vector3 d = transform.right;

        float2 pos = new float2(p.x, p.y);
        float2 dir = new float2(d.x, d.y);

        if (customKnockBackOrigin != null)
        {
            float2 knockBackCenter = new float2(customKnockBackOrigin.position.x, customKnockBackOrigin.position.y) + customKnockBackOriginOffset;

            EnemySimulationWorld.Instance.RegisterCapsule(
            pos,
            dir,
            length,
            radius,
            damage, 
            knockBackCenter,
            knockbackMultiplier);

        }
        else
            EnemySimulationWorld.Instance.RegisterCapsule(
            pos,
            dir,
            length,
            radius,
            damage,
            knockbackMultiplier 
        );

        // Debug visual do disparo
        Debug.DrawLine(
            p,
            p + d * length,
            Color.yellow,
            0.2f
        );
    }

    void OnDrawGizmos()
    {
        Gizmos.color = Color.red;

        Vector3 start = transform.position;
        Vector3 dir = transform.right;
        Vector3 end = start + dir * length;

        DrawCapsule(start, end, radius);
    }

    void DrawCapsule(Vector3 start, Vector3 end, float radius)
    {
        Vector3 dir = (end - start).normalized;
        Vector3 right = Vector3.Cross(dir, Vector3.forward).normalized;

        Vector3 p1 = start + right * radius;
        Vector3 p2 = start - right * radius;
        Vector3 p3 = end + right * radius;
        Vector3 p4 = end - right * radius;

        Gizmos.DrawLine(p1, p3);
        Gizmos.DrawLine(p2, p4);

        Gizmos.DrawWireSphere(start, radius);
        Gizmos.DrawWireSphere(end, radius);
    }
}