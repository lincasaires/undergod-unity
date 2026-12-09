using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class FlyEnemyController : MonoBehaviour
{
    public MoveFlyEnemy moveFlyEnemy;
    public EnemyManager enemyManager;
    public float canMoveTimer = 0f;

    private void Start()
    {
    }
    private void OnEnable()
    {
        canMoveTimer = 0f;
    }
    //void FixedUpdate()
    //{

    //    if(canMoveTimer <=0){
    //        moveFlyEnemy.Move(enemyManager.GetTargetToFollow(), enemyManager.anchorFromTarget);
    //    }
    //    else{
    //        canMoveTimer -= Time.deltaTime;
    //    }
    //}

}
