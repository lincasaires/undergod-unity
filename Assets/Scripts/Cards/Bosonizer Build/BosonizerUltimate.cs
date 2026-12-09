using System.Collections;
using System.Collections.Generic;
using UnityEngine;


[CreateAssetMenu(fileName = "Bosonizer Ultimate Card", menuName = "Cards/Bosonizer/BosonizerUltimateCard")]

public class BosonizerUltimate : Card
{

    public override void Activate()
    {
        PlayerManager.instance.bosonJailBox = true;
    }
 

    public override float GetRarity()
    {
        return 100f;
    }
}
