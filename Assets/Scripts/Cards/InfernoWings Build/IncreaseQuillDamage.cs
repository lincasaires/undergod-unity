using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "Increase Quill Damage Card", menuName = "Cards/InfernoWings/Increase Quill Damage Card")]
public class IncreaseQuillDamage : Card
{
    public float percentageToIncrease = 20f;
    public override void Activate()
    {
        PlayerManager.instance.infernoWingsAttackDmgMultiplier += percentageToIncrease / 100;
        PlayerManager.instance.UpdateAllAttacksDamages();
    }
    public override float GetCurrentAttributeValue()
    {
        return PlayerManager.instance.GetInfernoWingsDmgPercentage() * 100;
    }
    public override float GetAttributeValueToIncrease()
    {
        return percentageToIncrease;
    }
}
