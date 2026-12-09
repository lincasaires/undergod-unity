using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class HitEffectPool : MonoBehaviour
{
    public static HitEffectPool instance;
    private List<GameObject> pooledHitEffects = new List<GameObject>(); 
    public int amountToPool = 50;
    public float spawnDelay = .06f;
    private float spawnDelayCountdown;

    [SerializeField] private GameObject hitEffectPrefab;
    private void Awake() {
        if(instance ==null){
            instance = this;
        }
    }

    private void Start() {
        //if (UndestructableGameManager.instance.isWebGL)
        //{
        //    amountToPool /= 2;
        //    spawnDelay *= 2;
        //}
        for (int i = 0; i < amountToPool; i++){
            GameObject obj = Instantiate(hitEffectPrefab, transform);
            obj.SetActive(false);
            pooledHitEffects.Add(obj);
        }
    }
    private void FixedUpdate() {
        spawnDelayCountdown -= Time.deltaTime;
    }

    public GameObject GetPooledHitEffect(){
        for (int i = 0; i < pooledHitEffects.Count; i++)
        {
            if(!pooledHitEffects[i].activeInHierarchy && CanSpawn()){
                return pooledHitEffects[i];
            }
        }
        return null;

    }
    private bool CanSpawn(){
        if(spawnDelayCountdown <= 0f && !PlayerManager.instance.isDead){
            spawnDelayCountdown = spawnDelay;
            return true;

        }
        return false;
    }


}
