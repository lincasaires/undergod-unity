using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "Spawn Bonus Card Card", menuName = "Cards/Grinder/SpawnBonusCardCard")]
public class SpawnBonusCard : Card
{

    public int qntToSpawn = 3;
    public override void Activate()
    {
        
        Game_Manager.instance.InstantiateXCardPrefab(qntToSpawn, 0.1f);
        Game_Manager.instance.currentInstantiatedCards -= qntToSpawn;

    }

    
    public override float GetAttributeValueToIncrease()
    {
        return qntToSpawn;
    }
}
