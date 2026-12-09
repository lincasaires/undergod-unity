using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(menuName = "Skills/ShockWave")]
public class ShockWave : Skill
{
    
    public float _pushForce = 2f;

    public override bool HoldActivate(GameObject player)
    {   
        if(CanCast()){
            CastShockWave.instance.Activate();          
        return true;
        }
        return false;
    }
    public override void ActivateEquipment()
    {
        PlayerManager.instance.trombeta.SetActive(true);
    }




}
