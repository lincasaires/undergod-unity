using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class TutorialMonster : MonoBehaviour
{
    //private float collisionTimer = .1f;
    //void FixedUpdate(){
    //    collisionTimer -= Time.deltaTime;
    //}
    //private void OnTriggerEnter2D(Collider2D other) {
        
    //    if(collisionTimer <=0){
    //        TakeDamage(other, Random.Range(10,20), false);
    //        collisionTimer = .1f;
    //    }
        
    //}

    //void TakeDamage(Collider2D collider,float damage, bool isDoubleDamage){
    //    float damageToTake = damage + PlayerManager.instance.furyDamage + PlayerManager.instance.AerialAttackDamage();
    //    bool isCriticalHit = PlayerManager.instance.IsCriticalDamage();

    //    damageToTake += damageToTake/10 * Random.value;
    //    if(isCriticalHit){
    //        damageToTake *= PlayerManager.instance.criticalDamage;
    //        //if(enemyManager.IsVisible(render))
    //        SoundManager.PlaySound(SoundManager.Sound.EnemyGetCriticalHit,SoundManager.Volume.EffectVolume, transform.position, true);
    //    }
    //    else{
    //        SoundManager.PlaySound(SoundManager.Sound.EnemyGetHit,SoundManager.Volume.EffectVolume, transform.position, true);
    //    }

        
    //        PlayHitEffect(collider);
    //        CastDamagePopup(((int)damageToTake),isCriticalHit, isDoubleDamage);
        
    //}

    //void PlayHitEffect(Collider2D collider){
            
    //        GameObject hitEffect = HitEffectPool.instance.GetPooledHitEffect();
    //        if (hitEffect != null){
    //            hitEffect.transform.position = transform.position;
    //            hitEffect.SetActive(true);
    //        }           
    //} 

    //void CastDamagePopup(int damage, bool isCriticalHit, bool isDoubleDamage){

    //    GameObject dmgPopup = DamagePopupPool.instance.GetPooledDamagePopup();
    //    if(dmgPopup!= null){
    //        TextMeshPro text = dmgPopup.transform.GetComponent<TextMeshPro>();
    //        dmgPopup.transform.position = transform.position;
    //        dmgPopup.SetActive(true);
    //        if(isDoubleDamage){
    //            dmgPopup.GetComponent<DamagePopupActivator>().moveVector *= 2;
    //            text.color = new Color(255f, 255f, 7f);
    //        }
    //        if(isCriticalHit){
    //            text.fontSize *= 1.5f;
    //            text.color = new Color32(242,38,19,255); 
    //            text.sortingOrder = 100;             
    //        }
    //        text.SetText(damage.ToString());
    //    }
    //} 
}
