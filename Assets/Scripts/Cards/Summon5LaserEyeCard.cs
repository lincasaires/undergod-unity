using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "Summon 5 Laser Eye Card", menuName = "Cards/Sumon5LaserEyeCard")]

public class Summon5LaserEyeCard : Card
{
    public GameObject laserEyePrefab;
    public int qntToSummon = 5;
    public override void Activate()
    {
        for(int i = 0; i < qntToSummon; i++){
            Instantiate(laserEyePrefab,Game_Manager.instance.player.transform.position,Quaternion.identity);

        }
    }
    public override float GetRarity()
    {
        return Game_Manager.instance.overWhelmingCardsRarity.laserEyex5CardRarity/1000;
    }
    public override bool PreRequisite()
    {
         if(Game_Manager.instance.gameLevel <= 6){
             return false;
         }
        return base.PreRequisite();
    }
}
