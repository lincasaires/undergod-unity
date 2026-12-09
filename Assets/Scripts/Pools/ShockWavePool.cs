using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ShockWavePool : MonoBehaviour
{
    public static ShockWavePool instance;
    private List<GameObject> pooledShockWave = new List<GameObject>(); 
    public int amountToPool = 40;

    [SerializeField] private GameObject ShockWavePrefab;
    private void Awake() {
        if(instance ==null){
            instance = this;
        }
    }

    private void Start() {
        for (int i = 0; i < amountToPool; i++){
            GameObject obj = Instantiate(ShockWavePrefab, transform);
            obj.SetActive(false);
            pooledShockWave.Add(obj);
        }
    }

    public GameObject GetPooledShockWave(){
        for (int i = 0; i < pooledShockWave.Count; i++)
        {
            if(!pooledShockWave[i].activeInHierarchy){
                
                return pooledShockWave[i];
            }
        }
        return null;

    }
}
