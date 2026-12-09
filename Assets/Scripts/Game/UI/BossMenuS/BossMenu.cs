using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BossMenu : ScriptableObject
{
    public string bossName;
    public Sprite bossMenuBgSprite;
    public Sprite unlockedHabilitySprite;
    public int habilityControlIndex;
    public KeyCode unlockedHabilityKey;
    public string unlockedHabilityName;
    public string unlockedHabilityDescription;
    [TextArea]
    public string menuDescription;

    public virtual void Activate(){
        BuildMenuManager.instance.GetComponent<RectTransform>().anchoredPosition = new Vector2(0, -81f);
    }
    public virtual string FillHabilityUnlockedText(){
        if(habilityControlIndex >=0)
            return unlockedHabilityName + " Ability Unlocked! Press " + AllPlayerSkills.instance.skillKeys[habilityControlIndex] + " to conjure";
        else if (unlockedHabilityKey != KeyCode.None)
            return unlockedHabilityName + " Ability Unlocked! Press " + unlockedHabilityKey + " to conjure";
        else
            return unlockedHabilityName + " Ability Unlocked!";
    }

}
