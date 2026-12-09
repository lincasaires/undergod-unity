using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "B_Summon Laser Eye Card", menuName = "Cards/PhotonBlaster/B_SumonLaserEyeCard")]
public class B_SummonLaserEye : Card
{
    public GameObject laserEyePrefab;
    public int qntToInstantiate = 2;
    public override void Activate()
    {
        for (int i = 0; i < qntToInstantiate; i++)
        {
            Instantiate(laserEyePrefab, Game_Manager.instance.player.transform.position, Quaternion.identity);

        }
    }
    public override bool PreRequisite()
    {
        return AllPlayerSkills.instance.laserBeam.CanEnableCardBuild();
    }

    public override float GetAttributeValueToIncrease()
    {
        return qntToInstantiate;
    }
}
