using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BulletPool : MonoBehaviour
{
    public static BulletPool instance;
    private List<GameObject> pooledBullet = new List<GameObject>(); 
    public int amountToPool = 20;

    [SerializeField] private GameObject bulletPrefab;
    private void Awake() {
        if(instance ==null){
            instance = this;
        }
    }

    private void Start() {
        for (int i = 0; i < amountToPool; i++){
            GameObject obj = Instantiate(bulletPrefab, transform);
            obj.SetActive(false);
            pooledBullet.Add(obj);
        }
    }

    public GameObject GetPooledBullet(){
        for (int i = 0; i < pooledBullet.Count; i++)
        {
            if(!pooledBullet[i].activeInHierarchy){
                return pooledBullet[i];
            }
        }
        return null;
    }
    public void PoolMore(int qnt){
        for (int i = 0; i < qnt; i++){
            GameObject obj = Instantiate(bulletPrefab, transform);
            obj.SetActive(false);
            pooledBullet.Add(obj);
        }
    }
}
