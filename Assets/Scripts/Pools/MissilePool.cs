using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MissilePool : MonoBehaviour
{
    public static MissilePool instance;
    private List<GameObject> pooledMissile = new List<GameObject>(); 
    public int amountToPool = 20;
    public float explodeCountDown = 0f;
    [SerializeField] private GameObject missilePrefab;
    private void Awake() {
        if(instance ==null){
            instance = this;
        }
    }
    private void FixedUpdate()
    {
        explodeCountDown -= Time.deltaTime;
    }

    private void Start() {
        for (int i = 0; i < amountToPool; i++){
            GameObject obj = Instantiate(missilePrefab, transform);
            obj.SetActive(false);
            pooledMissile.Add(obj);
        }
    }

    public GameObject GetPooledMissile(){
        for (int i = 0; i < pooledMissile.Count; i++)
        {
            if(!pooledMissile[i].activeInHierarchy){
                return pooledMissile[i];
            }
        }
        return null;

    }
    public void PoolMore(int amountToPool){
        for (int i = 0; i < amountToPool; i++){
            GameObject obj = Instantiate(missilePrefab, transform);
            obj.SetActive(false);
            pooledMissile.Add(obj);
        }
        MissileExplosionPool.instance.PoolMore(amountToPool *3);
    }
    public bool CanExplode()
    {
        //if (explodeCountDown <= 0f)
        //{
        //    explodeCountDown = 0.001f;
        //    return true;
        //}
        //return false;
        return true;
    }
}
