//using UnityEngine;
//using Unity.Mathematics;

//public class WeaponLine : WeaponBase
//{
//    public float length = 10f;

//    protected override void Fire()
//    {
//        float2 dir = new float2(transform.right.x, transform.right.y);
//        EnemySimulationWorld.Instance.RegisterLine(
//            new float2(transform.position.x, transform.position.y),
//            dir,
//            length,
//            damage,
//            knockback
//        );
//    }
//    void OnDrawGizmos()
//    {
//        Gizmos.color = Color.cyan;

//        Vector3 start = transform.position;
//        Vector3 end = start + transform.right * length;

//        Gizmos.DrawLine(start, end);
//    }
//}