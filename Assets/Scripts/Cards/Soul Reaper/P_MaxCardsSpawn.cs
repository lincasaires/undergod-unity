using System.Collections;
using System.Collections.Generic;
using UnityEngine;


[CreateAssetMenu(fileName = "P_MaxCardsSpawn Card", menuName = "Cards/SoulReaper/P_MaxCardsSpawn")]

public class P_MaxCardsSpawn : SR_AttributeCard
{

    public override ref float GetAttributeToBeIncreased()
    {
        return ref DataManager.instance._playerAttributes.permanentMaxCardSpawnValue;
    }
}
