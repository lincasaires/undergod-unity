using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ShurikenPool : MonoBehaviour
{
    public static ShurikenPool instance;
    private List<GameObject> pooledShuriken = new List<GameObject>(); 
    public int amountToPool = 20;

    [SerializeField] private GameObject standingShurikenPrefab;
    private void Awake() {
        if(instance ==null){
            instance = this;
        }
    }

    private void Start() {
        for (int i = 0; i < amountToPool; i++){
            GameObject obj = Instantiate(standingShurikenPrefab, transform);
            obj.SetActive(false);
            pooledShuriken.Add(obj);
        }
    }

    public GameObject GetpooledShuriken(){
        for (int i = 0; i < pooledShuriken.Count; i++)
        {
            if(!pooledShuriken[i].activeInHierarchy){
                return pooledShuriken[i];
            }
        }
        return null;

    }
    public void PoolMore(int amountToPool){
        for (int i = 0; i < amountToPool; i++){
            GameObject obj = Instantiate(standingShurikenPrefab, transform);
            obj.SetActive(false);
            pooledShuriken.Add(obj);
        }
    }
}
