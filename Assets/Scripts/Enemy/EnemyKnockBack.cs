using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EnemyKnockBack : MonoBehaviour
{
    //[SerializeField] private EnemyManager enemyManager;
    ////[SerializeField] private float knockbackCooldown = 0.2f;
    
    //private float knockbackForce;
    ////private float knockbackCooldownCountdown = 0f;
    //private float freezeEnemieMovementTime = 0f;


    //void OnEnable()
    //{
    //    //knockbackCooldown = 0;
    //    knockbackForce = (PlayerManager.instance.playerAttributes.KnockbackForce - enemyManager._attributes.knockBackResistance)/2;
    //    if (knockbackForce < 20)
    //    {
    //        knockbackForce = 20;
    //    }
    //    if (knockbackForce > 100) 
    //    {
    //        knockbackForce = 100;
    //    }
    //    freezeEnemieMovementTime = knockbackForce / 150;
    //    freezeEnemieMovementTime = freezeEnemieMovementTime > .5f ? .5f : freezeEnemieMovementTime;
    //}

    ////void OnTriggerEnter2D(Collider2D collision)
    ////{
    ////    if ((collision.gameObject.CompareTag("SwordSlash") || collision.gameObject.CompareTag("ShockWave") || collision.gameObject.CompareTag("LaserSkill")))//  || collision.gameObject.CompareTag("LightningBolt"))) //
    ////    {

    ////        KnockBack();
    ////    }
    ////}

    //float distanceFromPlayer;
    //Vector2 knockbackDirection;
    //public void KnockBack(){
    //    //if(knockbackCooldownCountdown <=0){
            
    //        distanceFromPlayer = Vector2.Distance(Game_Manager.instance.player.transform.position, enemyManager.transform.position)/100 + 1;
    //        knockbackDirection = (transform.position - Game_Manager.instance.player.transform.position).normalized;

    //        GetComponent<EnemyMovementHandler>().canMoveTimer = freezeEnemieMovementTime / distanceFromPlayer ;
    //        enemyManager.rb.velocity = Vector2.zero;
    //        // Aplica a força de knockback no inimigo
    //        enemyManager.rb.AddForce(knockbackDirection * knockbackForce/distanceFromPlayer, ForceMode2D.Impulse);
    //        //knockbackCooldownCountdown = knockbackCooldown;
    //        //Invoke("ResetAttackedStatus", 0.1f);

    //    //}

    //}
    

    ////void ResetAttackedStatus(){
    ////    enemyManager.isAttacked = false;
    ////}

    ////public void KnockBackTimerUpdate(){
    ////    knockbackCooldownCountdown -= Time.deltaTime;
    ////}
}
