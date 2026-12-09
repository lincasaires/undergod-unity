using System.Collections;
using System.Collections.Generic;
using UnityEngine;


[CreateAssetMenu(fileName = "Spawn Bomb Card", menuName = "Cards/Bomber/SpawnBombCard")]
public class SpawnBomb : Card
{
    public override void Activate()
    {
        PlayerManager.instance.spawnBomb = true;
        MissilePool.instance.PoolMore(15);
    }

    public override float GetRarity()
    {
        return 100f;
    }

    
}
