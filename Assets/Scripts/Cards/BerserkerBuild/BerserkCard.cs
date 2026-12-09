using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "Berserk Card", menuName = "Cards/Berserker/BerserkCard")]
public class BerserkCard : Card
{
    public float berserkTime;
    
    public override void Activate()
    {
        PlayerManager.instance.IncreaseBerserkTime(berserkTime);
    }

    public override float GetCurrentAttributeValue()
    {
        return PlayerManager.instance.berserkTime+0.001f;
    }
    public override float GetAttributeValueToIncrease()
    {
        return berserkTime;
    }
}
