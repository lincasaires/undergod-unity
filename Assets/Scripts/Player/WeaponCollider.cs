using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;
using System.Globalization;

public class WeaponCollider : MonoBehaviour
{
   // //public float colliderCooldown;
   // //private Collider2D myCollider;
   // //private float colliderTimer = 0.1f;
   // //private float colliderDurationTimer = 0.01f;
   // [SerializeField] private bool knockBack = true;
   // [SerializeField] private float collideCooldown = 0.05f;
   // private float damageToDeal;
   // private float loadDamageTimer = 0f;
   // private float collideTimer = 0f;
   // private int randomizer = 1;
   // private bool isCritDamage;
   // private bool isDoubleDamage;

   // //private void Awake()
   // //{
   // //    myCollider = GetComponent<Collider2D>();
   // //}
   // private void LateUpdate()
   // {
   //     //colliderTimer -= Time.deltaTime;
   //     loadDamageTimer -= Time.deltaTime;
   //     collideTimer -= Time.deltaTime;
   //     UpdateDamageToDeal();
   //     //TurnOnOffCollider();
        
   // }

   // //private void TurnOnOffCollider()
   // //{
   // //    if (colliderTimer <= 0)
   // //    {
   // //        colliderTimer = .1f;
   // //        myCollider.enabled = true;
   // //    }
   // //    if (myCollider.isActiveAndEnabled)
   // //    {
   // //        colliderDurationTimer -= Time.deltaTime;
   // //        if (colliderDurationTimer <=0)
   // //        {
   // //            colliderDurationTimer = .01f;
   // //            myCollider.enabled = false;
   // //        }
   // //    };
   // //}

   // //private void OnTriggerEnter2D(Collider2D collision)
   // //{
   // //    DealDamage(collision);
       
   // //}

   // private void KnockBackEnemy(Collider2D enemyCollider)
   // {
   //     if (enemyCollider.GetComponent<EnemyKnockBack>() != null)
   //     {

   //         enemyCollider.GetComponent<EnemyKnockBack>().KnockBack();
   //     }
        
   // }

   // private void UpdateDamageToDeal()
   // {
   //     if (loadDamageTimer <=0)
   //     {
   //         loadDamageTimer = 0.1f;
   //         damageToDeal = (PlayerManager.instance.tagAndDamage[gameObject.tag] + PlayerManager.instance.furyDamage + PlayerManager.instance.AerialAttackDamage()) * PlayerManager.instance.BerserkFactor();
   //         randomizer = randomizer >= 10 ? 1 : randomizer+1;
   //         damageToDeal += (damageToDeal / 10) * randomizer ;
   //     }
   // }

   // private void DealDamage(Collider2D enemyCollider)
   // {
   //     if (collideTimer<=0 && enemyCollider.GetComponent<EnemyColliderStuff>().isHit.isHit != true)
   //     {
   //         collideTimer = collideCooldown;
   //         enemyCollider.GetComponent<EnemyColliderStuff>().isHit = new IsHit(true, PlayerManager.instance.IsCriticalDamage(), PlayerManager.instance.IsDoubleDamage(), damageToDeal, enemyCollider.ClosestPoint(transform.position));
   //         KnockBackEnemy(enemyCollider);
   //     }

   // }

   // void _PlayHitVisualEffect(Vector2 position)
   // {
   //     GameObject hitEffect = HitEffectPool.instance.GetPooledHitEffect();
   //     if (hitEffect != null)
   //     {
   //         hitEffect.transform.position = position;
   //         hitEffect.SetActive(true);
   //     }
   // }
   // void _PlayIronHitEffect(Vector2 position)
   // {
   //     SoundManager.PlaySound(SoundManager.Sound.IronHit, SoundManager.Volume.EffectVolume, position, true);
   //     GameObject ironHitEffect = IronHitEffectPool.instance.GetPooledIronHitEffect();
   //     if (ironHitEffect != null)
   //     {
   //         ironHitEffect.transform.position = position;
   //         ironHitEffect.SetActive(true);
   //     }
   // }
   // //void _CastDamagePopup(Vector2 position,bool isCriticalHit, bool isDoubleDamage)
   // //{
   // //    if (damagePopupTimer < 0)
   // //    {
   // //        GameObject dmgPopup = DamagePopupPool.instance.GetPooledDamagePopup();
   // //        if (dmgPopup != null)
   // //        {
   // //            TextMeshPro text = dmgPopup.transform.GetComponent<TextMeshPro>();
   // //            dmgPopup.transform.position = position;
   // //            dmgPopup.SetActive(true);
   // //            if (isDoubleDamage)
   // //            {
   // //                dmgPopup.GetComponent<DamagePopupActivator>().moveVector *= 2;
   // //                text.color = new Color(255f, 255f, 7f);
   // //            }
   // //            if (isCriticalHit)
   // //            {
   // //                text.fontSize *= 1.2f;
   // //                text.color = new Color32(242, 38, 19, 255);
   // //                text.sortingOrder = 100;
   // //            }
   // //            text.SetText(damageToDeal.ToString("N0", new CultureInfo("de-DE")));
   // //            damagePopupTimer = DamagePopupPool.instance.damagePopupCooldown;
   // //        }

   // //    }
   //// }
   







   // //private void DealDamage()
   // //{

   // //}
}
