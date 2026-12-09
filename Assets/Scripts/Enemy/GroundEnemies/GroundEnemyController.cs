using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class GroundEnemyController : MonoBehaviour
{
    public MoveGroundEnemy moveGroundEnemy;
    public EnemyManager enemyManager;

    
    private void Start() {
   }
    void FixedUpdate(){
        moveGroundEnemy.Move();
    }
}
