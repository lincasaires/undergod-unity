using System.Collections;
using System.Collections.Generic;
using UnityEngine;
[CreateAssetMenu(menuName = "Skills/GrowSpikes")]

public class GrowSpikes : Skill
{
    
    public override bool HoldActivate(GameObject player)
    {
        if(CanCast()){
            if(!PlayerManager.instance.spikeIsActive){
                SkillsMono.instance.CastSpikeSkill(.3f,3);
                PlayerManager.instance.spikeIsActive = true;
                PlayerManager.instance.spikesSkillColliders.SetActive(true);
            }
            //else{
            //    SkillsMono.instance.CastSpikeSkill(.5f,0);
            //    PlayerManager.instance.spikeIsActive = false;
            //}
            OldSoundManager.PlaySound(OldSoundManager.Sound.GrowSpikes, OldSoundManager.Volume.EffectVolume, Game_Manager.instance.player.transform.position);
        return true;
        }
        return false;
    }

    public override void BeginCooldown(GameObject player)
    {
        SkillsMono.instance.CastSpikeSkill(.5f, 0);
        PlayerManager.instance.spikeIsActive = false;
        PlayerManager.instance.spikesSkillColliders.SetActive(false);
    }
    public override void ActivateEquipment()
    {
        PlayerManager.instance.playerSpikes.SetActive(true);
    }
}
