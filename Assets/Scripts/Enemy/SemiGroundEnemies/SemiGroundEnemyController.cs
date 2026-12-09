using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SemiGroundEnemyController : MonoBehaviour
{
    public MoveSemiGroundEnemy moveSemiGroundEnemy;
    public EnemyManager enemyManager;



    //void FixedUpdate(){
    //    //moveSemiGroundEnemy.Move(enemyManager.GetTargetToFollow().position,enemyManager.anchorFromTarget);
    //}
    
    // public void UpdatePositionY(){
    //     float distanceYFromPlayer;
    //     distanceYFromPlayer = transform.position.y - Game_Manager.instance.player.transform.position.y;
    //     if(Mathf.Abs(distanceYFromPlayer) >= Mathf.Abs(enemyManager.maxDistanceFromPlayer)){
    //         if(distanceYFromPlayer >= 0){
    //             transform.position = new Vector2(transform.position.x,Game_Manager.instance.player.transform.position.y + enemyManager.maxDistanceFromPlayer - 135f);
    //         }
    //         else{
    //             transform.position = new Vector2(transform.position.x,Game_Manager.instance.player.transform.position.y - enemyManager.maxDistanceFromPlayer + 135f);
    //         }
    //         enemyManager.rb.velocity = Vector2.zero;
    //     }
    // }
}
