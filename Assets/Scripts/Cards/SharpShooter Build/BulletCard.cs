using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "Bullet Card", menuName = "Cards/SharpShooter/BulletCard")]

public class BulletCard : Card
{
    public int qntBulletsToIncrease = 1;
    public override void Activate()
    {
        PlayerManager.instance.numOfBullets += qntBulletsToIncrease;
        BulletPool.instance.PoolMore(qntBulletsToIncrease*10);
    }
    public override string ExtraDescription()
    {
        return "\n(Current = " + PlayerManager.instance.numOfBullets.ToString() + " rounds)";
    }
    
}
