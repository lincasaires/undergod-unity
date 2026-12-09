using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MoveFlyEnemy : MonoBehaviour
{
    [SerializeField] FlyEnemyController flyEnemyController;
    [HideInInspector]public float acceleration = 3;
    public bool rotateToPlayer = true;
    private Vector2 currentVelocity;



    public void Move(Transform targetToFollow, Vector3 anchor){

        
    }

    

    
}
