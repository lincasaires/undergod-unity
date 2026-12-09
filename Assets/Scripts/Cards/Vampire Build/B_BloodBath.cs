using System.Collections;
using System.Collections.Generic;
using UnityEngine;


[CreateAssetMenu(fileName = "B_Blood Bath Card", menuName = "Cards/Vampire/B_BloodBathCard")]
public class B_BloodBath : Card
{

    public float qntToIncrease = 0.02f;
    public override void Activate()
    {
        PlayerManager.instance.bloodBathEffectivity += qntToIncrease;
    }
    public override bool PreRequisite()
    {
        return !UndestructableGameManager.IsDemoMode && AllPlayerSkills.instance.vampire.CanEnableCardBuild();//skill.CanEnableCardBuild
    }
}
