using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "Spam Lightning Bolt Card", menuName = "Cards/StormBringer/SpamLightningBoltCard")]
public class SpamLightningBolt : Card
{
    public override void Activate()
    {
        PlayerManager.instance.canSpamLightningBolt = true;
        Game_Manager.instance.rain.SetActive(true);
        LightningBoltPool.instance.PoolMore(10);
    }
    public override float GetRarity()
    {
        return 100f;
    }
    
}
