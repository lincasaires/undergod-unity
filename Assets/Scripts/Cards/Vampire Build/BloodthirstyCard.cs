using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "Bloodthirsty Card", menuName = "Cards/Vampire/BloodthirstyCard")]
public class BloodthirstyCard : Card
{
    public float strengthToIncrease = 10f;
    public override void Activate()
    {
        CardSkillFunctions.instance.IncreaseBloodCollectorStrength(strengthToIncrease);
    }
}
