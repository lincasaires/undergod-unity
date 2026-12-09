using System.Collections.Generic;
using UnityEngine;

public class EnemySpawner : MonoBehaviour
{
    public static EnemySpawner Instance;
    public GameObject[] enemiesSpawnOrder;
    public GameObject[] bossesToSpawn;
    public float spawnBossTime = 5f;
    public float spawnInterval = 0.1f;
    public float spawnRadiusMin = 18f;
    public float spawnRadiusMax = 24f;

    public int  maxEnemies = 4000;

    float timer;
    private int respawnCount = 0;
    public int maxRespawnBlob = 100;
    private float changeRespawnPositionTimer = 10;
    public float changeRespawnPositionCooldown = 10;
    private float changeCurrentEnemyToSpawnTimer = 0;
    public float changeCurrentEnemyToSpawnCooldown = 1;
    Vector2 currentRespawnOffset;

    public GameObject currentEnemyToSpawn;
    [HideInInspector] public int biggerEnemyIndexSelected = 0;
    private bool canSpawn = true;
    public bool canSpawnBoss = true;
    public int qntBossesSpawned = 0;
    public int qntUnlockedSkillSlots = 0;

    private void Awake()
    {
        Instance = this;
        changeCurrentEnemyToSpawnTimer = changeCurrentEnemyToSpawnCooldown;
        maxEnemies = UndestructableGameManager.instance.maxEnemies;
        qntUnlockedSkillSlots = UndestructableGameManager.instance.GetQntUnlockedSkillSlots();
        //qntUnlockedSkillSlots = qntUnlockedSkillSlots == 0 ? 1 : qntUnlockedSkillSlots;
    }
    private void Start()
    {
        canSpawn = !Game_Manager.IsFirstPlay();
        canSpawnBoss = !Game_Manager.IsFirstPlay();
    }

    void Update()
    {
        if (Game_Manager.instance.elapsedTime < 3)
            return;

        //if (EnemySimulationWorld.Instance.enemyCount >= maxEnemies || !canSpawn)
        if (!canSpawn)
            return;

        timer += Time.deltaTime;// * PlayerManager.instance.playerAttributes.matchSpeed;
        if (timer >= spawnInterval || EnemySimulationWorld.Instance.enemyCount < maxEnemies / 3)
        {
            timer = 0;

            SpawnGroup();
        }
        changeRespawnPositionTimer += Time.deltaTime;
        if (changeRespawnPositionTimer >= changeRespawnPositionCooldown)
        {
            ChangeRespawnOffset();
            changeRespawnPositionTimer = 0;
        }
        changeCurrentEnemyToSpawnTimer += Time.deltaTime;
        if (changeCurrentEnemyToSpawnTimer > changeCurrentEnemyToSpawnCooldown)
        {
            if (PlayerManager.GetTimeAlive() > spawnBossTime && canSpawnBoss)
            {
                qntBossesSpawned++;
                currentEnemyToSpawn = GetBossEnemy();
                spawnBossTime *= 2;
                Debug.Log("Boss set to currentEnemyToSpawn");
            }
            else
            {
                currentEnemyToSpawn = GetRandomEnemy();
            }
            if (currentEnemyToSpawn == null)
            {
                currentEnemyToSpawn = GetRandomEnemy();
            }
            changeCurrentEnemyToSpawnTimer = 0;
        }
    }
    public GameObject GetRandomEnemy()
    {
        // tempo decorrido
        float elapsedTime = PlayerManager.GetTimeAlive();

        // índice máximo permitido (arredondando para baixo)
        int playerLevelFactor = (DataManager.instance._playerAttributes.playerLvl / (300 / (1+qntUnlockedSkillSlots)));
        playerLevelFactor = playerLevelFactor < 1 ? 1 : playerLevelFactor;
        int maxIndex = Mathf.FloorToInt((elapsedTime / 60) + playerLevelFactor);
        // maxIndex = maxIndex < 5 ? 5 : maxIndex;

        // garantir que não ultrapasse o tamanho do array
        maxIndex = Mathf.Min(maxIndex, enemiesSpawnOrder.Length - 1);

        int minIndex = maxIndex / 2;


        // sorteia um índice entre 0 e maxIndex (inclusive)
        int randomIndex = Random.Range(minIndex, maxIndex + 1);

        if (randomIndex> biggerEnemyIndexSelected)
        {
            biggerEnemyIndexSelected = randomIndex;
        }
        return enemiesSpawnOrder[randomIndex];
    }


    public GameObject GetBossEnemy()
    {
        //int[] availableBosses = new int[bossesToSpawn.Length - 1];
        List<int> availableBosses = new List<int>();
        int maxIndex = qntBossesSpawned > 1 ? bossesToSpawn.Length : bossesToSpawn.Length - 1;
        for (int i = 0; i < maxIndex; i++)
        {
            BossEnemy manager = bossesToSpawn[i].GetComponent<BossEnemy>();
            Skill skill = manager.skillToUnlock;
            if (!skill.GetIsEnabled() && !skill.GetIsEnabledForOnce())
            {
                availableBosses.Add(i);
                Debug.Log("boss " + (i) + "isAvailable");
            }

        }
        if (availableBosses.Count == 0)
        {
            canSpawnBoss = false;
            return GetRandomEnemy();
        }
        int randomIndex = availableBosses[Random.Range(0, availableBosses.Count)];

        return bossesToSpawn[randomIndex];//[randomIndex];
    }


    private void ChangeRespawnOffset()
    {
        respawnCount = 0;
        currentRespawnOffset = GetRandomOffset();
    }

    void SpawnGroup()
    {
        int groups = GetSpawnAmount();
        Vector2 playerPos = EnemyGlobals.instance.targetToFollowPos;
       

        for (int g = 0; g < groups; g++)
        {
            Vector2 center = GetSpawnPosition(playerPos);

            int clusterSize = Random.Range(4, 14);

            for (int i = 0; i < clusterSize; i++)
            {
                GameObject enemy = EnemyPool.Instance.Get();
                if (enemy == null) return;

                Vector2 offset = Random.insideUnitCircle * 20f;

                Vector2 pos = center + offset;

                if (enemy.GetComponent<EnemyManager>() is BossEnemy)
                {
                    pos *= 3;
                }
                enemy.transform.position = pos;

                EnemySimulationWorld.Instance.RegisterEnemy(enemy);

            }
        }
    }


    public Vector2 GetSpawnPosition(Vector2 playerPos)
    {
        Vector2 offset = GetRandomOffset();

        return playerPos + offset;
    }


    private Vector2 GetRandomOffset()
    {
        float angle;

        // player indo pra cima
        if (PlayerManager.instance.rb.velocity.y >= 0f)
        {
            // 0 a 180 graus
            angle = Random.Range(0f, Mathf.PI);
        }
        else
        {
            // 0 a 360 graus
            angle = Random.Range(0f, Mathf.PI * 2);
            //angle = Random.Range(Mathf.PI, Mathf.PI * 2f);
        }

        float radius = Random.Range(spawnRadiusMin, spawnRadiusMax);
        
        
        if (Game_Manager.EasyPression())
        {
            angle = Random.Range(0f, Mathf.PI * 2);
            radius = spawnRadiusMax;

        }

        Vector2 offset = new Vector2(Mathf.Cos(angle), Mathf.Sin(angle)) * radius;
        return offset;
    }

    public Vector2 GetRespawnPosition(Vector2 playerPos)
    {
        respawnCount++;
        if (respawnCount >= maxRespawnBlob)
        {
            ChangeRespawnOffset();
        }
        return playerPos + currentRespawnOffset + Random.insideUnitCircle * 200f;
    }

    int GetSpawnAmount()
    {
        float time = (1+ UndestructableGameManager.instance.matchSpeed)*(PlayerManager.GetTimeAlive()+1);

        return 1 + (int)(time / 30f);
    }

}