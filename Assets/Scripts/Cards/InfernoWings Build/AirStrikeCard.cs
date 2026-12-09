using System.Collections;
using System.Collections.Generic;
using UnityEngine;


[CreateAssetMenu(fileName = "AirStrike", menuName = "Cards/InfernoWings/AirStrike")]
public class AirStrikeCard : Card
{
    public float percentageToIncrease;
    public override void Activate()
    {
        PlayerManager.instance.aerialAttackFactor += (percentageToIncrease / 100) * UndestructableGameManager.instance.matchSpeed;
        foreach (SpriteRenderer wing in PlayerManager.instance.playerWingSprites)
        {
            wing.material = PlayerManager.instance.infernoWingMaterial;
        }
    }
    public override float GetRarity()
    {
        return 100f;
    }
}
