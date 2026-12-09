using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "Giant Sword Card", menuName = "Cards/SwordMaster/GiantSwordCard")]
public class GiantSwordCard : Card
{
    public float percentageToIncreaseSlash = 50;
    public float percentageToIncreaseCable = 20;
    public float percentageToIncreaseBlade = 100;
    private const float MaxSwordScale = 6.5f;
    private const float MaxSlashSize = 14;
    public override void Activate()
    {
        PlayerManager.instance.swordCableSpriteRenderer.transform.localScale*=(100 + percentageToIncreaseCable)/100;
        if(PlayerManager.instance.swordCableSpriteRenderer.transform.localScale.x > MaxSwordScale)
        {
            PlayerManager.instance.swordCableSpriteRenderer.transform.localScale = new Vector3(MaxSwordScale, MaxSwordScale, 1);
        }
        float newX = PlayerController.instance.slash.transform.localScale.x * (100 + percentageToIncreaseSlash) / 100;
        float newY = PlayerController.instance.slash.transform.localScale.y * (100 + percentageToIncreaseSlash/3) / 100;

        PlayerController.instance.slash.transform.localScale = new Vector3(newX, newY, 1);

        newX = PlayerManager.instance.swordBladeSpriteRenderer.transform.localScale.x * (100 + percentageToIncreaseBlade / 2) / 150;
        newY = PlayerManager.instance.swordBladeSpriteRenderer.transform.localScale.y * (100 + percentageToIncreaseBlade) / 120;

        PlayerManager.instance.swordBladeSpriteRenderer.transform.localScale= new Vector3(newX, newY, 1);

        if (PlayerController.instance.slash.transform.localScale.x > MaxSlashSize)
        {
            PlayerController.instance.slash.transform.localScale = new Vector3(MaxSlashSize, PlayerController.instance.slash.transform.localScale.y, 1);
        }
    }
    public override float GetRarity()
    {
        return 100;
    }
}
