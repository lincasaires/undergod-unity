using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "Blood Bath Card", menuName = "Cards/Vampire/BloodBathCard")]
public class BloodBathCard : Card
{
    public float qntToIncrease = 0.02f;
    public override void Activate()
    {
        PlayerManager.instance.bloodBathEffectivity += qntToIncrease;
    }
}
