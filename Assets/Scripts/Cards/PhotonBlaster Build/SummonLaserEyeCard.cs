using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "Summon Laser Eye Card", menuName = "Cards/PhotonBlaster/SumonLaserEyeCard")]


public class SummonLaserEyeCard : Card
{
    public GameObject laserEyePrefab;
    public int qntToInstantiate = 2;
    public override void Activate()
    {
        for(int i = 0; i<qntToInstantiate; i++)
        {
            Instantiate(laserEyePrefab,Game_Manager.instance.player.transform.position,Quaternion.identity);

        }
    }

    public override float GetAttributeValueToIncrease()
    {
        return qntToInstantiate;
    }

}
