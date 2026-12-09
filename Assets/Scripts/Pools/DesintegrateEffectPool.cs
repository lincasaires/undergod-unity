using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class DesintegrateEffectPool : MonoBehaviour
{
    public static DesintegrateEffectPool instance;
    private List<GameObject> pooledDesintegrateEffects = new List<GameObject>();
    public int amountToPool = 50;
    public float spawnDelay = .06f;
    private float spawnDelayCountdown;

    public GameObject DesintegrateEffectPrefab;
    private void Awake()
    {
        if (instance == null)
        {
            instance = this;
        }
    }

    private void Start()
    {
        if (!UndestructableGameManager.instance.isWebGL)
        {
            spawnDelay = 0;
        }
        for (int i = 0; i < amountToPool; i++)
        {
            GameObject obj = Instantiate(DesintegrateEffectPrefab, transform);
            obj.SetActive(false);
            pooledDesintegrateEffects.Add(obj);
        }
        
    }
    private void FixedUpdate()
    {
        spawnDelayCountdown -= Time.deltaTime;
    }

    public GameObject GetPooledDesintegrateEffect()
    {
        for (int i = 0; i < pooledDesintegrateEffects.Count; i++)
        {
            if (!pooledDesintegrateEffects[i].activeInHierarchy && CanSpawn())
            {
                return pooledDesintegrateEffects[i];
            }
        }
        return null;

    }

    private bool CanSpawn()
    {

        if (spawnDelayCountdown <= 0f && !PlayerManager.instance.isDead)
        {
            spawnDelayCountdown = spawnDelay;
            return true;

        }
        return false;
    }
}
