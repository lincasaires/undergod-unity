using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "Smart Shuriken Card", menuName = "Cards/RazorMaster/SmartShurikenCard")]
public class SmartShuriken : Card
{
    public GameObject smartShurikenPrefab;

    public override void Activate()
    {
        Instantiate(smartShurikenPrefab,PlayerController.instance.mousePos, Quaternion.identity);
    }

    public override float GetRarity()
    {
        return 100f;
    }



    
}
