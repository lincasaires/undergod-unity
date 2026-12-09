using System.Collections;
using System.Collections.Generic;
using UnityEngine;


[CreateAssetMenu(fileName = "Hemorrhage Card", menuName = "Cards/CrystalSpine/HemorrhageCard")]
public class HemorrhageCard : Card
{
    public float valueToDecrease = 0.1f;
    public override void Activate()
    {
        PlayerManager.instance.bleedCooldown -= valueToDecrease;
    }
}
