using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class WebPool : MonoBehaviour
{
    public static WebPool instance;
    private List<GameObject> pooledWeb = new List<GameObject>(); 
    public int amountToPool = 20;

    [SerializeField] private GameObject webPrefab;
    private void Awake() {
        if(instance ==null){
            instance = this;
        }
    }

    private void Start() {
        for (int i = 0; i < amountToPool; i++){
            GameObject obj = Instantiate(webPrefab, transform);
            obj.SetActive(false);
            pooledWeb.Add(obj);
        }
    }

    public GameObject GetPooledWeb(){
        for (int i = 0; i < pooledWeb.Count; i++)
        {
            if(!pooledWeb[i].activeInHierarchy){
                return pooledWeb[i];
            }
        }
        return null;

    }
}
