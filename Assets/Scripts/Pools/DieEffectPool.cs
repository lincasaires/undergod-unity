using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class DieEffectPool : MonoBehaviour
{
    public static DieEffectPool instance;
    private List<GameObject> pooledDieEffects = new List<GameObject>(); 
    private List<GameObject> pooledSoftDieEffects = new List<GameObject>(); 
    public int amountToPool = 50;
    public float spawnDelay = .06f;
    private float spawnDelayCountdown;

    [SerializeField] private GameObject DieEffectPrefab;
    [SerializeField] private GameObject SoftDieEffectPrefab;
    private void Awake() {
        if(instance ==null){
            instance = this;
        }
    }

    private void Start() {
        if (!UndestructableGameManager.instance.isWebGL)
        {
            spawnDelay = 0;
        }
        for (int i = 0; i < amountToPool/2; i++){
            GameObject obj = Instantiate(DieEffectPrefab, transform);
            obj.SetActive(false);
            pooledDieEffects.Add(obj);
        }
        for (int i = 0; i < amountToPool/2; i++){
            GameObject obj = Instantiate(SoftDieEffectPrefab, transform);
            obj.SetActive(false);
            pooledSoftDieEffects.Add(obj);
        }
    }
    private void FixedUpdate()
    {
        spawnDelayCountdown -= Time.deltaTime;
    }

    public GameObject GetPooledDieEffect(){
        try
        {
            for (int i = 0; i < pooledDieEffects.Count; i++)
            {

                if(!pooledDieEffects[i].activeInHierarchy && CanSpawn()){
                    return pooledDieEffects[i];
                }
            }

        }
        catch (System.Exception e)
        {
            Debug.LogError("Erro GetPooledDieEffect" + e);
            throw;
        }
        return null;

    }
    public GameObject GetPooledSoftDieEffect(){
        try
        {
            for (int i = 0; i < pooledSoftDieEffects.Count; i++)
            {
                if(!pooledSoftDieEffects[i].activeInHierarchy){
                    return pooledSoftDieEffects[i];
                }
            }

        }
        catch (System.Exception e)
        {
            Debug.LogError("Erro GetPooledSoftDieEffect" + e);
            throw;
        }
        return null;
    }
    public void SetTriggerObj(GameObject obj)
    {
        foreach(Transform enemyDieEffect in transform)
        {
            foreach(Transform bloodEffect in enemyDieEffect)
            {
                bloodEffect.GetComponent<ParticleSystem>().trigger.AddCollider(obj.GetComponent<Collider2D>());
            }
        }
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
