using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BossSpawner : MonoBehaviour
{
    public GameObject bossPrefab;
    public Transform parentObject;

    public int bossIndex;
    public float minEnemyKilled = 100f;
    public float maxElapsedTime = 1000f;

    void LateUpdate()
    {
        if((Game_Manager.instance.enemyKilled >= minEnemyKilled || maxElapsedTime < Game_Manager.instance.elapsedTime) && DataManager.instance.deadBosses[bossIndex] == false){
            SpawnBoss();
        }
    }

    void SpawnBoss(){
        GameObject boss = Instantiate(bossPrefab, transform.position, Quaternion.identity, parentObject);
        boss.transform.position = new Vector2(Game_Manager.instance.player.transform.position.x - 160f, 75f);
        Destroy(this);
    }
}
