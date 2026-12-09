using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class DetectEnemiesAround : MonoBehaviour
{
     public float detectionRadius = 30f;
     public float castShockWaveCooldown = 10f;
     private float castShockWaveCooldownCountdown = 10f;
     private float activateColliderCountdown = .5f;
    public LayerMask enemyLayerMask;
    private void Start() {
        castShockWaveCooldownCountdown = castShockWaveCooldown;
    }

    private void Update()
    {
        if (castShockWaveCooldownCountdown <= 0 && activateColliderCountdown <=0 && PlayerManager.instance.shockWaveEnemyCloseChance > 0){
            activateColliderCountdown = .5f;
            Collider2D[] hitColliders = Physics2D.OverlapCircleAll(transform.position, detectionRadius, enemyLayerMask);

            if (hitColliders.Length > 0)
            {
                CastShockWave();
            }
        }
        activateColliderCountdown -= Time.deltaTime;
        castShockWaveCooldownCountdown -= Time.deltaTime;
    }

    void CastShockWave(){
        if(CardSkillFunctions.instance.ShockWaveCloseEnemyOnChance())
            castShockWaveCooldownCountdown = castShockWaveCooldown;
    }

    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(transform.position, detectionRadius);
    }
}
