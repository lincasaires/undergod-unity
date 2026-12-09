using System.Collections;
using System.Collections.Generic;
using UnityEngine;


[CreateAssetMenu(fileName = "Eclipse Card", menuName = "Cards/Vampire/EclipseCard")]
public class UpgradeVampSkill : Card
{
    public override void Activate()
    {
        BloodWeaponPool.instance.PoolMore(1);
    }
    public override float GetRarity()
    {
        return 100;
    }
}
