using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class IronHitEffectPool : MonoBehaviour
{
    public static IronHitEffectPool instance;
    private List<GameObject> pooledIronHitEffects = new List<GameObject>();
    public int amountToPool = 50;
    public float spawnDelay = .06f;
    private float spawnDelayCountdown;

    [SerializeField] private GameObject ironHitEffectPrefab;
    private void Awake()
    {
        if (instance == null)
        {
            instance = this;
        }
    }

    private void Start()
    {
        //if (UndestructableGameManager.instance.isWebGL)
        //{
        //    amountToPool /= 2;
        //    spawnDelay *= 2;
        //}
        for (int i = 0; i < amountToPool; i++)
        {
            GameObject obj = Instantiate(ironHitEffectPrefab, transform);
            obj.SetActive(false);
            pooledIronHitEffects.Add(obj);
        }
    }
    private void FixedUpdate()
    {
        spawnDelayCountdown -= Time.deltaTime;
    }

    public GameObject GetPooledIronHitEffect()
    {
        for (int i = 0; i < pooledIronHitEffects.Count; i++)
        {
            if (!pooledIronHitEffects[i].activeInHierarchy && CanSpawn())
            {
                return pooledIronHitEffects[i];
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
