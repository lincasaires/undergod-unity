using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EnemyMovementHandler : MonoBehaviour
{
    public EnemyManager enemyManager;
    public Movement movement;

    

    private void Awake()
    {
        if (enemyManager == null)
        {
            enemyManager = GetComponent<EnemyManager>();
        }
        movement.enemyManager = enemyManager;
        movement = Instantiate(movement, transform);

        movement.enemyMovementHandler = this;
    }
   
    public void Move()
    {

            movement.Move();

    }


}
