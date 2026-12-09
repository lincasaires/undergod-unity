using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "B_CrystalSpine Card", menuName = "Cards/CrystalSpine/B_CrystalSpineCard")]
public class B_CrystalSpineCard : Card
{
    public override void Activate()
    {
        //PlayerManager.instance.playerSpikes.GetComponent<BleedApplier>().enabled = true;
        //foreach (GameObject bleedApplier in PlayerManager.instance.spikeBleedApplier)
        //{
        //    bleedApplier.SetActive(true);
        //}
        PlayerManager.instance.canApplyBleeding = true;

        DamagePopupPool.instance.PoolMore(100);
    }
    public override bool PreRequisite()
    {
        return AllPlayerSkills.instance.growSpikes.CanEnableCardBuild();
    }
}
