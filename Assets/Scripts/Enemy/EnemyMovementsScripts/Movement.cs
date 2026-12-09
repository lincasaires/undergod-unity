using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Movement : ScriptableObject
{
    public Vector3 targetPosition;
    public EnemyMovementHandler enemyMovementHandler;
    public EnemyManager enemyManager;
    public virtual void Move()
    {

    }

    //public virtual void Accelerate()
    //{

    //}
    //public virtual float GetVelocity()
    //{

    //    return enemyManager.velocity;
           
    //}
    //public virtual Vector2 GetTargetPosition()
    //{
        
    //    return targetPosition;
           
    //}
    //public virtual void SetTargetPosition()
    //{
    //    //SpatialPartition2D.Instance.UpdateObject(enemyMovementHandler.gameObject, enemyMovementHandler.transform.position);
        
    //    targetPosition = enemyManager.GetTargetToFollow().position + (Vector3)enemyManager.anchorFromTarget - (Vector3)enemyManager.transform.position;
           
    //}
    
    
}


