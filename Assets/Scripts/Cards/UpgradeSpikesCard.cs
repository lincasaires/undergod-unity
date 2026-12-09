using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "Upgrade Spikes Card", menuName = "Cards/UpgradeSpikesCard")]
public class UpgradeSpikesCard : Card
{
    public LayerMask layerToBecome;
    public string tagToBecome;


    public override void Activate()
    {
        ChangeLayer(PlayerManager.instance.playerSpikes.transform);
        ChangeTags(PlayerManager.instance.playerSpikes.transform);
    }

    public override float GetRarity()
    {
        return Game_Manager.instance.overWhelmingCardsRarity.upgradeSpikesCardRarity/1000;
    }

    public override bool PreRequisite()
    {
        if(Game_Manager.instance.gameLevel <= 4){
            return false;
        }
        return base.PreRequisite();
    }
    private void ChangeLayer(Transform parent)
    {
        parent.gameObject.layer = GetLayerFromMask(layerToBecome);

        // Percorre todos os objetos filhos recursivamente
        for (int i = 0; i < parent.childCount; i++)
        {
            Transform child = parent.GetChild(i);
            ChangeLayer(child);
        }
    }
    private void ChangeTags(Transform parent)
    {
        parent.gameObject.tag = tagToBecome;

        // Percorre todos os objetos filhos recursivamente
        for (int i = 0; i < parent.childCount; i++)
        {
            Transform child = parent.GetChild(i);
            ChangeTags(child);
        }
    }

    private int GetLayerFromMask(LayerMask layerMask)
    {
        int maskValue = layerMask.value;
        int layer = 0;
        while (maskValue > 0)
        {
            maskValue = maskValue >> 1;
            layer++;
        }
        return layer - 1;
    }
}
