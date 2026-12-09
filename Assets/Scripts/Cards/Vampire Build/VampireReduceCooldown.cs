using System.Collections;
using System.Collections.Generic;
using UnityEngine;


[CreateAssetMenu(fileName = "Vampire Reduce Cooldown Card", menuName = "Cards/Vampire/VampireReduceCooldownCard")]
public class VampireReduceCooldown : Card
{
    public override void Activate()
    {
        PlayerManager.instance.vampireBaseCooldown = 0;
    }

    public override float GetRarity()
    {
        return 100;
    }
}
