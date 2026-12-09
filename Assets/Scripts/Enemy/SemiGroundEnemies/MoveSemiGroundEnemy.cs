using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MoveSemiGroundEnemy : MonoBehaviour
{
    [SerializeField] SemiGroundEnemyController groundEnemyController;

    [HideInInspector]public float acceleration = 1;
    //Vector2 direction;

    public void Move(Vector2 targetPosition, Vector2 anchor){

    }


}
