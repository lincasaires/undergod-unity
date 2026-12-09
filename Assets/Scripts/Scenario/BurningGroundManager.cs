using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BurningGroundManager : MonoBehaviour
{
    public float activateColliderDelay;
    public float colliderReactivateCooldown = 1f;
    public float damage = 1f;
    public CircleCollider2D collide;
    private void OnEnable() {
        collide.enabled = false;
        Invoke("ActivateCollider",activateColliderDelay);
    }

    private void ActivateCollider(){
        collide.enabled = true;
    }
    private void ReactivateCollider(){
        collide.enabled = true;
    }

    private void OnTriggerEnter2D(Collider2D other) {
        if(other.CompareTag("Player")){
            Game_Manager.instance.playerCurrentHp -= Game_Manager.instance.playerCurrentHp*damage/100;
            LifeBarManager.instance.UpdateLifeBar(true);
            collide.enabled = false;
            Invoke("ReactivateCollider",colliderReactivateCooldown);
        }
    }
}
