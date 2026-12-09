using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(menuName = "Skills/Missile")]
public class Missile : Skill
{
    public int qntMissilesOnPress = 10;
    public float qntMissilesOnTime = 3;
    public override bool HoldActivate(GameObject player)
    {
        return CastMissiles(qntMissilesOnPress);
    }


    private bool CastMissiles(int qntMissiles)
    {
        if (PlayerStaff.instance != null && CanCast())
        {
            float coolDown = GetActiveTime() / qntMissiles;
            SkillsMono.instance.CastMissile(qntMissiles, coolDown);
            return true;
        }
        return false;
    }

    public override void ActivateEquipment()
    {
        PlayerManager.instance.missileShooter.SetActive(true);
    }
}
