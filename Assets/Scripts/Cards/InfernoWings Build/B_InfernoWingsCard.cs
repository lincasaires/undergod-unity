using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "B_InfernoWingsCard", menuName = "Cards/InfernoWings/B_InfernoWingsCard")]
public class B_InfernoWingsCard : Card
{
    public override void Activate()
    {
        BulletPool.instance.PoolMore(15);
        PlayerManager.instance.TurnWingShooter(true);
    }
    public override bool PreRequisite()
    {
       return !(UndestructableGameManager.IsDemoMode || UndestructableGameManager.instance.isWebGL);
    }
}
