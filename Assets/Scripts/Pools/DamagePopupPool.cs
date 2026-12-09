using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class DamagePopupPool : MonoBehaviour
{
    public static DamagePopupPool instance;
    private List<GameObject> pooledDamagePopup = new List<GameObject>(); 
    private List<GameObject> pooledSoftDamagePopup = new List<GameObject>(); 
    public int amountToPool = 20;
    public float spawnDelay = .06f;
    public float damagePopupCooldown = .5f;
    //public float damagePopupCountdown = .5f;
    private float spawnDelayCountdown;
    [HideInInspector]public int activeChilds = 0;

    [SerializeField] private GameObject damagePopupPrefab;
    [SerializeField] private GameObject softDamagePopupPrefab;
    private void Awake() {
        if(instance ==null){
            instance = this;
        }
        spawnDelayCountdown = spawnDelay;
    }

    private void Start() {
        //if (UndestructableGameManager.instance.isWebGL)
        //{
        //    amountToPool /= 2;
        //    spawnDelay *= 2;
        //}
        for (int i = 0; i < amountToPool/2; i++){
            GameObject obj = Instantiate(damagePopupPrefab, transform);
            obj.SetActive(false);
            pooledDamagePopup.Add(obj);
        }
        for (int i = 0; i < amountToPool*2; i++){
            GameObject obj = Instantiate(softDamagePopupPrefab, transform);
            obj.SetActive(false);
            pooledSoftDamagePopup.Add(obj);
        }
    }
    private void FixedUpdate() {
        spawnDelayCountdown -= Time.deltaTime;
        //damagePopupCountdown -= Time.deltaTime;
    }

    public GameObject GetPooledDamagePopup(){
        if (!PlayerManager.instance.isDead)
        {

            for (int i = 0; i < pooledDamagePopup.Count; i++)
            {
                if (CanSpawn())
                {
                    if(!pooledDamagePopup[i].activeInHierarchy){
                        return pooledDamagePopup[i];
                    }
                    else
                    {
                        return GetSoftPooledDamagePopup();
                    }

                }
                else
                {
                    return GetSoftPooledDamagePopup();
                }
            }
        }
        return null;

    }
    public GameObject GetSoftPooledDamagePopup(){
        for (int i = 0; i < pooledSoftDamagePopup.Count; i++)
        {
            if(!pooledSoftDamagePopup[i].activeInHierarchy){
                return pooledSoftDamagePopup[i];
            }
        }
        return null;

    }
    public void PoolMore(int qnt)
    {
        for (int i = 0; i < qnt / 2; i++)
        {
            GameObject obj = Instantiate(damagePopupPrefab, transform);
            obj.SetActive(false);
            pooledDamagePopup.Add(obj);
        }
        for (int i = 0; i < qnt*2; i++)
        {
            GameObject obj = Instantiate(softDamagePopupPrefab, transform);
            obj.SetActive(false);
            pooledSoftDamagePopup.Add(obj);
        }
    }

    private bool CanSpawn()
    {

            if ((spawnDelayCountdown <= 0f || activeChilds <= 50))
            {
                spawnDelayCountdown = spawnDelay;
                return true;

            }
        return false;
    }
}
