using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "Summon Shuriken Card", menuName = "Cards/RazorMaster/SummonShurikenCard")]

public class SummonShurikenCard : Card
{
    public GameObject shurikenPrefab;
    public int qntToSpawn = 2;
    public override void Activate()
    {
        for(int i = 0; i<qntToSpawn; i++){
            Instantiate(shurikenPrefab,Game_Manager.instance.player.transform.position,Quaternion.identity);

        }
    }

    public override float GetAttributeValueToIncrease()
    {
        return qntToSpawn;
    }
}
