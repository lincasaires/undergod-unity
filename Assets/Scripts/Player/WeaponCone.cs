//using UnityEngine;
//using Unity.Mathematics;

//public class WeaponCone : WeaponBase
//{
//    public float length = 4f;
//    public float angle = 90f;

//    protected override void Fire()
//    {
//        float2 dir = new float2(transform.right.x, transform.right.y);
//        EnemySimulationWorld.Instance.RegisterCone(
//            new float2(transform.position.x, transform.position.y),
//            dir,
//            angle,
//            length,
//            damage,
//            knockback
//        );
//    }
//    void OnDrawGizmos()
//    {
//        Gizmos.color = Color.green;

//        Vector3 origin = transform.position;
//        Vector3 dir = transform.right;

//        float halfAngle = angle * 0.5f;

//        Vector3 left = Quaternion.Euler(0, 0, -halfAngle) * dir;
//        Vector3 right = Quaternion.Euler(0, 0, halfAngle) * dir;

//        Gizmos.DrawLine(origin, origin + left * length);
//        Gizmos.DrawLine(origin, origin + right * length);
//    }
//}