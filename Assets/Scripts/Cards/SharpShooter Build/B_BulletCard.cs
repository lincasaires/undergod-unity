using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "B_Bullet Card", menuName = "Cards/SharpShooter/B_BulletCard")]
public class B_BulletCard : Card
{
    public int qntBulletsToIncrease = 1;
    public override void Activate()
    {
        //BuildActivate(buildCardType);
        PlayerManager.instance.numOfBullets += qntBulletsToIncrease;
        BulletPool.instance.PoolMore(qntBulletsToIncrease*10);
    }

    public override float GetCurrentAttributeValue()
    {
        return PlayerManager.instance.numOfBullets;
    }
    public override float GetAttributeValueToIncrease()
    {
        return qntBulletsToIncrease;
    }
}
