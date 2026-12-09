using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EnemyPoolManager : MonoBehaviour
{
    public static EnemyPoolManager instance;

   // [HideInInspector] public int maxRespawns;
   // public int maxEnemiesAlive = 100;
   // [HideInInspector] public static GameObject currentPool;
   // [HideInInspector] public List<GameObject> allPools = new List<GameObject>();
   // //public List<EnemyManager> allEnemiesList = new();

   //// [HideInInspector] public EnemyPool currentPoolScript;
   // private float posToGoUpdateTimer = 1f;
   // private float bleedCountDown = 1f;
   // //private float batchUpdateCountDown = 0f;
   // private int batchPoolIterator = 0;
   // private void Awake()
   // {
   //     if (instance == null)
   //     {
   //         instance = this;
   //     }

   // }
    //private void Update()
    //{

    //    //AnimateAllEnemies();

    //    if (batchPoolIterator >= transform.childCount)
    //    {
    //        batchPoolIterator = 0;
    //    }
    //    //CallFunctionFromPoolEnemies(enemyManager => enemyManager.GetComponent<EnemyColliderStuff>().BatchUpdate(), batchPoolIterator);
    //    BatchUpdateFromAllEnemies();
    //    batchPoolIterator++;
    //    //UpdateEnemyManagerFromAllEnemies();
    //}
    //private void LateUpdate()
    //{
    //   // PosToGoUpdate();
    //    BleedingUpdate();
    //    //UpdateAllEnemiesPos();
    //    //Debug.Log("qntEnemiesAlive " + GetQntEnemiesAlive());

    //}
    //private void FixedUpdate()
    //{
    //    //MoveAllEnemies();

    //}
    //private void BleedingUpdate()
    //{
    //    bleedCountDown -= Time.deltaTime;
    //    if (bleedCountDown <= 0)
    //    {
    //        bleedCountDown = PlayerManager.instance.bleedCooldown;
    //        //CallFunctionFromAllEnemies(enemyManager => enemyManager.TakeBleedDamage());
    //    }
    //}
    //private void PosToGoUpdate()
    //{
    //    posToGoUpdateTimer -= Time.deltaTime;
    //    if (posToGoUpdateTimer <= 0)
    //    {
    //        posToGoUpdateTimer = 1f;
    //        //CallFunctionFromAllEnemies(enemyManager => enemyManager.movementHandler.movement.SetTargetPosition());


    //    }
    //}

    //private void MoveAllEnemies()
    //{
    //    //CallFunctionFromAllEnemies(enemyManager => enemyManager.movementHandler.Move());

    //}
    //private void UpdateAllEnemiesPos()
    //{
    //        CallFunctionFromAllEnemies(enemyManager => enemyManager.UpdatePosition());

    //}
    //private void UpdateEnemyManagerFromAllEnemies()
    //{
    //    //CallFunctionFromAllEnemies(enemyManager => enemyManager.CustomUpdate());

    //}

    //private void BatchUpdateFromAllEnemies()
    //{
    //   // CallFunctionFromAllEnemies(enemyManager => enemyManager.BatchUpdate());

    //    CallFunctionFromPoolEnemies(enemyManager => enemyManager.GetComponent<EnemyManager>().BatchUpdate(), batchPoolIterator);

    //}





    //public GameObject LoadNewPool(GameObject newPool)
    //{
    //    if (currentPool != null)
    //    {

    //        currentPoolScript.isErasingPool = true; //Erase current pool
    //    }
    //    currentPool = Instantiate(newPool, Game_Manager.instance.player.transform.position, Quaternion.identity, transform);
    //    UpdatePoolList();

    //    currentPoolScript = currentPool.GetComponent<EnemyPool>();
    //    return currentPool;
    //}

    //private void UpdatePoolList()
    //{
    //    allPools.Add(currentPool);
    //    if (TooMuchPools())
    //    {
    //        allPools.RemoveRange(0, 2);
    //        //TryToDeleteAPool();
    //    }
    //}
    //private bool TooMuchPools()
    //{
    //    return allPools.Count >= (5 * PlayerManager.instance.matchSpeed);
    //}
    //private void TryToDeleteAPool()
    //{
    //    foreach (GameObject enemy in allPools[1].transform)
    //    {
    //        if (enemy.activeSelf)
    //        {
    //            return;
    //        }
    //    }
    //    allPools.RemoveAt(1);
    //}

    //public void ShuffleChildrenPositions()
    //{
    //    List<Transform> children = new List<Transform>();
    //    foreach (Transform child in transform)
    //    {
    //        children.Add(child);
    //    }

    //    int n = children.Count;
    //    while (n > 1)
    //    {
    //        n--;
    //        int k = Random.Range(0, n + 1);
    //        Transform temp = children[k];
    //        children[k] = children[n];
    //        children[n] = temp;
    //    }

    //    for (int i = 0; i < children.Count; i++)
    //    {
    //        children[i].SetSiblingIndex(i);
    //    }
    //}
    //public GameObject FindClosestEnemyFromPlayer()
    //{
    //    float closestDistance = Mathf.Infinity;
    //    GameObject closestEnemy = null;

    //    foreach (GameObject enemyPool in allPools)
    //    {
    //        if (enemyPool != null)
    //        {
    //            foreach (Transform enemyTransform in enemyPool.transform)
    //            {
    //                if (enemyTransform != null)
    //                {
    //                    float distance = Vector3.Distance(Game_Manager.instance.player.transform.position, enemyTransform.position);

    //                    if (distance < closestDistance && enemyTransform.gameObject.activeSelf)
    //                    {
    //                        closestDistance = distance;
    //                        closestEnemy = enemyTransform.gameObject;
    //                    }

    //                }
    //            }

    //        }


    //    }
    //    return closestEnemy;
    //}
    //public EnemyManager FindClosestEnemyFromPlayer(int radius)
    //{
    //    Vector2Int playerCell = SpatialPartition2D.Instance.GetCell(Game_Manager.instance.player.transform.position);

    //    return SpatialPartition2D.Instance.GetClosestEnemy(playerCell, radius);
    //}


    //public void ChangeAllEnemiesTarget(Transform target)
    //{
    //    foreach (GameObject enemyPool in allPools)
    //    {
    //        if (enemyPool != null)// && enemyPool.GetComponent<EnemyPool>().isErasingPool == false)
    //        {
    //            foreach (Transform enemyTransform in enemyPool.transform)
    //            {
    //                if (enemyTransform != null && !(enemyTransform.GetComponent<EnemyManager>() is BossEnemy))
    //                {
    //                    enemyTransform.GetComponent<EnemyManager>().targetToFollow = target;

    //                }
    //            }

    //        }
    //    }
    //}
    //public void CallFunctionFromAllEnemies(System.Action<EnemyManager> enemyAction)
    //{
    //    foreach (Transform enemyPool in transform)
    //    {
    //        if (enemyPool != null && enemyPool.GetComponent<EnemyPool>().isErasingPool == false)
    //        {
    //            foreach (Transform enemyTransform in enemyPool)
    //            {
    //                if (enemyTransform != null)
    //                {
    //                    var enemyManager = enemyTransform.GetComponent<EnemyManager>();
    //                    if (enemyManager != null && enemyAction != null)
    //                    {
    //                        enemyAction(enemyManager); // Chama a função passada como parâmetro
    //                    }
    //                }
    //            }
    //            //foreach (EnemyManager enemyManager in allEnemiesList)
    //            //{
    //            //    if (enemyManager != null && enemyAction != null)
    //            //    {
    //            //        enemyAction(enemyManager); // Chama a função passada como parâmetro
    //            //    }
    //            //}
    //        }
    //    }
    //}
    //public void CallFunctionFromPoolEnemies(System.Action<EnemyManager> enemyAction, int poolIndex)
    //{
    //    if (poolIndex < transform.childCount)
    //    {
    //        if (!transform.GetChild(poolIndex).GetComponent<EnemyPool>().isErasingPool)
    //        //{
    //        //foreach (Transform enemyTransform in transform.GetChild(poolIndex))
    //        //{
    //        //    if (enemyTransform != null && enemyTransform.gameObject.activeSelf )
    //        //    {
    //        //        var enemyManager = enemyTransform.GetComponent<EnemyManager>();
    //        //        if (enemyManager != null && enemyAction != null)
    //        //        {
    //        //            enemyAction(enemyManager); // Chama a função passada como parâmetro
    //        //        }
    //        //    }
    //        //}
    //        foreach (EnemyManager enemyManager in transform.GetChild(poolIndex).GetComponent<EnemyPool>().enemiesInPool)
    //        {
    //            if (enemyManager.gameObject.activeSelf)
    //            {
    //                //if (enemyManager != null && enemyAction != null)
    //                //{
    //                enemyAction(enemyManager); // Chama a função passada como parâmetro
    //                                           //}

    //            }
    //        }


    //        // }

    //    }


    //}

    //public void InvertAllEnemiesAnchor()
    //{
    //    foreach (GameObject enemyPool in allPools)
    //    {
    //        if (enemyPool != null)
    //        {
    //            foreach (Transform enemyTransform in enemyPool.transform)
    //            {
    //                if (enemyTransform != null)
    //                {
    //                    enemyTransform.GetComponent<EnemyManager>().InvertAnchor();

    //                }
    //            }

    //        }
    //    }
    //}

    //public int GetQntEnemiesAlive()
    //{
    //    int aliveCount = 0;
    //    foreach (GameObject enemyPool in allPools)
    //    {
    //        if (enemyPool != null)
    //        {
    //            foreach (Transform enemyTransform in enemyPool.transform)
    //            {
    //                if (enemyTransform != null && enemyTransform.gameObject.activeSelf)
    //                {
    //                    aliveCount++;

    //                }
    //            }

    //        }
    //    }
    //    //Debug.Log("QntEnemiesAlive: " + aliveCount);
    //    return aliveCount;
    //}


}