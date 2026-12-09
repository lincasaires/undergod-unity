using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class TakeDamageFromBossCollider : MonoBehaviour
{
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (UndestructableGameManager.instance.immortalPlayer)
        {
            return;
        }
        if (PlayerController.instance.CanReceiveDamage())
        {
            float damageToTake = (Game_Manager.instance.playerCurrentHp / 100 + 1) * (60 + (PlayerManager.GetTimeAlive()/180));
            PlayerManager.instance.TakeDamageFunction(damageToTake);

        }
    }
}
