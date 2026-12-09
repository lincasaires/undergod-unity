using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class LightningBoltPool : MonoBehaviour
{
    public static LightningBoltPool instance;
    private List<GameObject> pooledLightningBolt = new List<GameObject>();
    public int amountToPool = 20;
    public float spawnDelay = .01f;
    private float leftSpawnDelayCountdown;
    private float rightSpawnDelayCountdown;



    [SerializeField] private GameObject LightningBoltPrefab;
    private void Awake()
    {
        if (instance == null)
        {
            instance = this;
        }
        leftSpawnDelayCountdown = spawnDelay;
        rightSpawnDelayCountdown = spawnDelay;
    }

    private void Start()
    {
        for (int i = 0; i < amountToPool; i++)
        {
            CreateLightning(i);
        }
    }
    private void CreateLightning(int index)
    {
        GameObject obj = Instantiate(LightningBoltPrefab, transform);

        obj.SetActive(false);

        LightningBoltActivator item =
            obj.GetComponent<LightningBoltActivator>();

        if (item == null)
            item = obj.AddComponent<LightningBoltActivator>();

        item.side = (index % 2 == 0)
            ? LightningSide.Left
            : LightningSide.Right;

        pooledLightningBolt.Add(obj);
    }
    private void FixedUpdate()
    {
        leftSpawnDelayCountdown -= Time.deltaTime;
        rightSpawnDelayCountdown -= Time.deltaTime;
    }

    public LightningSide GetLightningSide(float posX)
    {
        if (posX < PlayerManager.instance.transform.position.x)
        {
            return LightningSide.Left;
        }
            return LightningSide.Right;
    }

    public GameObject GetPooledLightningBolt(LightningSide side,bool force = false)
    {
        for (int i = 0; i < pooledLightningBolt.Count; i++)
        {
            GameObject obj = pooledLightningBolt[i];

            if (obj.activeInHierarchy)
                continue;

            LightningBoltActivator item =
                obj.GetComponent<LightningBoltActivator>();

            if (item.side != side)
                continue;

            if (CanSpawn(side) || force)
                return obj;
        }

        return null;
    }
    private bool CanSpawn(LightningSide side)
    {
        if (PlayerManager.instance.isDead)
            return false;

        if (side == LightningSide.Left)
        {
            if (leftSpawnDelayCountdown > 0f)
                return false;

            leftSpawnDelayCountdown = spawnDelay;
            return true;
        }
        else
        {
            if (rightSpawnDelayCountdown > 0f)
                return false;

            rightSpawnDelayCountdown = spawnDelay;
            return true;
        }
    }
    public GameObject NewLightningBolt()
    {
        CreateLightning(pooledLightningBolt.Count);

        return pooledLightningBolt[pooledLightningBolt.Count - 1];
    }


    public void PoolMore(int amount)
    {
        for (int i = 0; i < amount; i++)
        {
            CreateLightning(pooledLightningBolt.Count);
        }
    }
}
public enum LightningSide
{
    Left,
    Right
}
