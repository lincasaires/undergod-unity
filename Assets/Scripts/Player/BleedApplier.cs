using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BleedApplier : MonoBehaviour
{
    public int factorValueToIncrease = 1;



    private void Start()
    {
        this.enabled = false;
    }
    private void OnTriggerEnter2D(Collider2D collider)
    {
        if(PlayerManager.instance.canApplyBleeding && collider.GetComponent<EnemyManager>() != null)
        {
            EnemyManager enemyManager = collider.GetComponent<EnemyManager>();
            
            if (enemyManager.bleedingFactor <PlayerManager.instance.maxBleedFactor)
            {
            collider.GetComponent<EnemyManager>().IncreaseBleedingFactor(factorValueToIncrease);

            }
        }

    }


    
}
