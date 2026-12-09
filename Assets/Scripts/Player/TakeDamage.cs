using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class TakeDamage : MonoBehaviour
{
    
    private LayerMask enemyLayer;
    //private float receiveDmgCooldown = 3f;


    void Start(){
        enemyLayer = Game_Manager.instance.enemyLayer;
    }


    //private void OnTriggerEnter2D(Collider2D collision){

    //    if (!UndestructableGameManager.instance.immortalPlayer)
    //    {
    //       if ((enemyLayer.value & (1 << collision.gameObject.layer)) != 0 && PlayerManager.instance.takeDamageCollider.enabled) 
    //        {            
    //            PlayerManager.instance.takeDamageCollider.enabled = false;
    //            if (collision.gameObject.GetComponent<RefferEnemyCollider>() != null)
    //            {
    //                TakeDamageFunction(collision.gameObject.GetComponent<RefferEnemyCollider>().enemyDamage);
    //            }
    //            else
    //            {
    //                TakeDamageFunction(collision.gameObject.GetComponent<EnemyManager>()._attributes.damage * (1+Game_Manager.instance.rageLevel));

    //            }
    //        }  

    //    }

    //}

    //void TakeDamageFunction(float enemyDamage){
    //    bool evaded = PlayerController.instance.Evade();
    //    float dmgToTake = (enemyDamage - (enemyDamage * PlayerManager.instance.defense));
    //    dmgToTake = (dmgToTake > PlayerManager.instance.playerAttributes.Health && !Game_Manager.instance.isMonsterRage) ? (PlayerManager.instance.playerAttributes.Health * 95 / 100) : dmgToTake;
    //    PlayerManager.instance.IncreaseReceiveDamageCooldown(PlayerManager.instance.aditionalReceiveDmgCooldown);
    //    if (evaded)
    //    {
    //        Vector2 popupPosition = new Vector2(Game_Manager.instance.player.transform.position.x - 20, Game_Manager.instance.player.transform.position.y + 20);
    //        GameObject evadedPopup = Instantiate(Game_Manager.instance.evadedPopupObj, popupPosition,Quaternion.Euler(0,0,0));
    //        evadedPopup.SetActive(true);
    //    }
    //    if(PlayerManager.instance.barrier<=0 && !evaded){
    //        CardSkillFunctions.instance.RechargeBarrier();
    //        SoundManager.PlaySound(SoundManager.Sound.PlayerGetHit, SoundManager.Volume.EffectVolume, transform.position);
    //        Game_Manager.instance.playerCurrentHp -= dmgToTake;
    //        PlayerManager.instance.UpdateFuryDamage();
    //        LifeBarManager.instance.UpdateLifeBar(true);
    //    }
    //    else if(PlayerManager.instance.barrier>0 && !evaded){
    //        PlayerManager.instance.barrier --;
    //        PlayerEffectManager.instance.RemoveBarrier();
    //        LifeBarManager.instance.UpdateBarrierBar(-1);
    //        //ExtraInfoManager.instance.UpdateGuardianAngelText();
    //    }    
    //    if (!Game_Manager.instance.isPaused){
    //        StartCoroutine(StopTime());

    //    }
    //}

    private IEnumerator StopTime()
    {
        PlayerManager.instance.anim.SetBool("isTakingDamage", true);
        PlayerManager.instance.anim.StopPlayback();
        PlayerManager.instance.anim.Play("TakeDamage");
        if(Time.timeScale>0.05f){
            Time.timeScale = 0.05f; // pausa o tempo

        }

        yield return new WaitForSecondsRealtime(0.6f); // espera pelo tempo de pausa
        PlayerManager.instance.anim.Play("Idle");
        PlayerManager.instance.anim.SetBool("isTakingDamage", false);


        if (!Game_Manager.instance.isPaused)
            Time.timeScale = 1f; // volta o tempo ao normal
    }
}
