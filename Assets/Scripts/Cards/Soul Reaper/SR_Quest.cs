using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public abstract class SR_Quest : SoulReaperCard
{
    public abstract ref bool QuestEnabled();
    public abstract ref int ObjectiveValue();
    
    public int reward = 1000;

    public override void Activate()
    {
        QuestEnabled() = true;    
    }
    public override int GetReward()
    {
        return reward;
    }

}
