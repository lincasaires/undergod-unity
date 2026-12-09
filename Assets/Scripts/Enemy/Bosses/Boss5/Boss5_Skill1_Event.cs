using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Boss5_Skill1_Event : MonoBehaviour
{
    public Boss5_Controller controller;
    public void OnSkill1AnimationEnd()
    {
        GameObject shockWave =  Instantiate(controller.skill1, transform.position, Quaternion.identity);
        shockWave.SetActive(true);
        OldSoundManager.PlaySound(OldSoundManager.Sound.ShockWave, OldSoundManager.Volume.EffectVolume, Utils.GetPositionBetween(PlayerManager.instance.transform.position, transform.position, 0.5f));
       // OldSoundManager.Play2DSound(OldSoundManager.Sound.ShockWave, OldSoundManager.Volume.EffectVolume, true);
        SoundManager.Play(SoundId.BossCastShockWave, Utils.GetPositionBetween(PlayerManager.instance.transform.position, transform.position, 0.5f));
    }
    public void OnSkillAnimationStart()
    {
        SoundManager.Play(SoundId.BossCastShockWave, Utils.GetPositionBetween(PlayerManager.instance.transform.position, transform.position, 0.5f));
    }
}
