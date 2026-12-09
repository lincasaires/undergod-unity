using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "UpgradeInfernoQuill", menuName = "Cards/InfernoWings/UpgradeInfernoQuill")]
public class UpgradeInfernoQuillCard : Card
{
    public int qntToIncrease = 1;

    public override void Activate()
    {
        PlayerManager.instance.numOfExtraBulletHit += qntToIncrease;
        BulletPool.instance.PoolMore(8);
    }

    public override float GetCurrentAttributeValue()
    {
        return PlayerManager.instance.numOfExtraBulletHit;
    }
    public override float GetAttributeValueToIncrease()
    {
        return qntToIncrease;
    }
}
