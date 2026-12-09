using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MissileExplosionPool : MonoBehaviour
{
    public static MissileExplosionPool instance;
    private List<GameObject> pooledExplosion = new List<GameObject>(); 
    public int amountToPool = 20;

    [SerializeField] private GameObject ExplosionPrefab;
    private void Awake() {
        if(instance ==null){
            instance = this;
        }
    }

    private void Start() {
        for (int i = 0; i < amountToPool; i++){
            GameObject obj = Instantiate(ExplosionPrefab, transform);
            obj.GetComponent<ExplosionActivator>().SetKnockbackOppositeToPlayer();
            obj.SetActive(false);
            pooledExplosion.Add(obj);
        }
    }

    public GameObject GetPooledExplosion(){
        for (int i = 0; i < pooledExplosion.Count; i++)
        {
            if(!pooledExplosion[i].activeInHierarchy){
                return pooledExplosion[i];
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
    
}
