using UnityEngine;
using System.Collections.Generic;

public class EnemyPool : MonoBehaviour
{
    public static EnemyPool Instance;

    public GameObject enemySlotPrefab;
    private int poolSize = 5000;

    Queue<GameObject> pool = new Queue<GameObject>();

    void Awake()
    {
        poolSize = UndestructableGameManager.instance.maxEnemies;
        if (Instance == null)
            Instance = this;
        else
            Destroy(gameObject);

        InitializePool();
    }
    private void Start()
    {
        DefineFirstEnemies();
    }
    void InitializePool()
    {
        try
        {

            for (int i = 0; i < poolSize; i++)
            {
                GameObject obj = Instantiate(enemySlotPrefab, transform);
                obj.SetActive(false);
                pool.Enqueue(obj);
            }
        }
        catch (System.Exception)
        {

            throw;
        }
    }
    void DefineFirstEnemies()
    { //not working
        GameObject inicialEnemie = EnemySpawner.Instance.GetRandomEnemy();// enemiesSpawnOrder[Random.Range(0, 5)];
        for (int i = 0; i < poolSize; i++)
        {
            GameObject slotObj = pool.Dequeue();
            EnemySlotLink slotScript = slotObj.GetComponent<EnemySlotLink>();
            Destroy(slotScript.manager.gameObject);
            GameObject newEnemy = Instantiate(inicialEnemie, slotScript.transform, false);
            slotScript.manager = newEnemy.GetComponent<EnemyManager>();

            newEnemy.transform.localPosition = Vector3.zero;
            newEnemy.transform.localRotation = Quaternion.identity;
            newEnemy.SetActive(false);

            slotObj.SetActive(false);
            pool.Enqueue(slotObj);
        }
    }

    public GameObject Get()
    {
        if (pool.Count == 0)
            return null;

        GameObject obj = pool.Dequeue();
        obj.SetActive(true);

        return obj;
    }

    public void Return(GameObject obj)
    {
        obj.SetActive(false);
        pool.Enqueue(obj);
    }
}