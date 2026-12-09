using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Quest_TimeAlive : SR_Quest
{
    public override ref int ObjectiveValue()
    {
        return ref DataManager.instance._playerAttributes.questLevelObjective;
        
    }

    public override ref bool QuestEnabled()
    {
        return ref DataManager.instance._playerAttributes.questLevel;
    }
}
