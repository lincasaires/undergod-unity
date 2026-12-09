using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "Blood Seeker Card", menuName = "Cards/Vampire/BloodSeekerCard")]
public class BloodSeekerCard : Card
{
    public float rangeToIncrease = 5f;
    public override void Activate()
    {
        CardSkillFunctions.instance.IncreaseBloodCollectorRadius(rangeToIncrease);
    }
    public override float GetCurrentAttributeValue()
    {
        return PlayerManager.instance.bloodCollector.GetComponentInChildren<ParticleSystemForceField>().endRange;
    }
    public override float GetAttributeValueToIncrease()
    {
        return rangeToIncrease;
    }
}
