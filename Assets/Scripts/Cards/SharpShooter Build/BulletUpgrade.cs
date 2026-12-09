using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "Bullet Upgrade Card", menuName = "Cards/SharpShooter/Bullet Upgrade Card")]
public class BulletUpgrade : Card
{
    public int qntToIncrease = 1;

    public override void Activate()
    {
        PlayerManager.instance.numOfExtraBulletHit += qntToIncrease;
        BulletPool.instance.PoolMore(8);
    }

    public override float GetRarity()
    {
        return 100f;
    }



    public override string ExtraDescription()
    {
        return "Current extra hits = " + PlayerManager.instance.numOfExtraBulletHit;
    }
}
