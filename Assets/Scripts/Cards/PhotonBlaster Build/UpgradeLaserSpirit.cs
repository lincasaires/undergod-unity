using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "Upgrade Laser Eye Card", menuName = "Cards/PhotonBlaster/UpgradeLaserEyeCard")]
public class UpgradeLaserSpirit : Card
{
    public override void Activate()
    {
        PlayerManager.instance.quazarEnabled = true;
    }

    public override float GetRarity()
    {
        return 100f;
    }
}
