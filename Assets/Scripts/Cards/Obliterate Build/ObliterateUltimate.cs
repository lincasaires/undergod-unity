using System.Collections;
using System.Collections.Generic;
using UnityEngine;


[CreateAssetMenu(fileName = "ObliterateUltimate Card", menuName = "Cards/Obliterate/ObliterateUltimate")]
public class ObliterateUltimate : Card
{
    public override void Activate()
    {
        PlayerManager.instance.obliterateUlt = true;
        base.Activate();
    }
    public override float GetRarity()
    {
        return 100f;
    }

}
