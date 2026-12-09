using System.Collections;
using System.Collections.Generic;
using UnityEngine;

//min15 max40

[CreateAssetMenu(fileName = "Explosion Radius Card", menuName = "Cards/Bomber/ExplosionRadiusCard")]
public class ExplosionRadiusCard : Card
{
    [Tooltip("inicial = 15  max = 40")]
    public float radiusToIncrease = 5f;
    public override void Activate()
    {
        PlayerManager.instance.explosionRadius += radiusToIncrease;
    }

    public override float GetCurrentAttributeValue()
    {
        return PlayerManager.instance.explosionRadius;
    }
    public override float GetAttributeValueToIncrease()
    {
        return radiusToIncrease;
    }




}
