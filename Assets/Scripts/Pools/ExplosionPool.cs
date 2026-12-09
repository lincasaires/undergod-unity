using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ExplosionPool : MonoBehaviour
{
    public static ExplosionPool instance;
    private List<GameObject> pooledExplosion = new List<GameObject>();
    private List<GameObject> pooledSoftExplosion = new List<GameObject>();
    public int amountToPool = 20;
    public float spawnDelay = .01f;
    private float spawnDelayCountdown;

    public  float _smokeMinLifeTime = 0.6f;
    public  float _smokeMaxLifeTime = 1;
    public  float _explosionMinLifeTime = 0.4f;
    public  float _explosionMaxLifeTime = 0.8f;
    public  int _sparksCycleCount = 1;
    public  int _sparksCount = 15;

    [SerializeField] private GameObject ExplosionPrefab;

    private void Awake() {
        if(instance ==null){
            instance = this;
        }
        spawnDelayCountdown = spawnDelay;// *3;
    }

    private void Start() {
        for (int i = 0; i < amountToPool; i++){
            GameObject obj = Instantiate(ExplosionPrefab, transform);
            obj.GetComponent<ExplosionActivator>().SetKnockbackMultiplier(0);
            obj.SetActive(false);
            pooledExplosion.Add(obj);
        }
    }
    private void FixedUpdate()
    {
        spawnDelayCountdown -= Time.deltaTime;
    }

    public GameObject GetPooledExplosion(bool force = false)
    {
        for (int i = 0; i < pooledExplosion.Count; i++)
        {
            if(!pooledExplosion[i].activeInHierarchy)
            {
                if (CanSpawn() || force)
                {
                    return pooledExplosion[i];

                }

            }
        }
        return null;

    }
    public GameObject GetPooledSoftExplosion()
    {
        for (int i = 0; i < pooledSoftExplosion.Count; i++)
        {
            if (!pooledSoftExplosion[i].activeInHierarchy)// && CanSpawnSoft())
            {
                return pooledSoftExplosion[i];
            }
        }
        return null;
    }


    public void PoolMore(int amountToPool){
        for (int i = 0; i < amountToPool; i++){
            GameObject obj = Instantiate(ExplosionPrefab, transform);
            obj.SetActive(false);
            pooledExplosion.Add(obj);
        }
    }

    private bool CanSpawn()
    {
        if ((spawnDelayCountdown <= 0f) && !PlayerManager.instance.isDead)
        {
            spawnDelayCountdown = spawnDelay;// *5;
            return true;

        }
        return false;
    }



}
