using System.Collections;
using System.Collections.Generic;
using UnityEngine;


[CreateAssetMenu(fileName = "InfernoQuill", menuName = "Cards/InfernoWings/InfernoQuill")]
public class InfernoQuillCard : Card
{

    public override void Activate()
    {
        //Decrease Shoot Cooldown
        PlayerManager.instance.bulletMaxCoolDown -= PlayerManager.BulletMaxCooldown / (GetMaxActivations()+1); 
        PlayerManager.instance.bulletMinCoolDown -= PlayerManager.BulletMinCooldown / (GetMaxActivations()+1);
        BulletPool.instance.PoolMore(2);

    }
}
