using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class LaserEyeAudioActivator : MonoBehaviour
{
    private SoundHandle laserSoundSrc;
    private Vector2 positionBetween;
    public Transform laserOriginTransform;
    public float pitch = 1.3f;
   
    private void OnEnable()
    {
        //laserSoundObj = OldSoundManager.PlaySound(OldSoundManager.Sound.LaserBeam, OldSoundManager.Volume.EffectVolume, pitch, transform.position, false);
        laserSoundSrc = SoundManager.SoundHandlerPlay(SoundId.BossLaserBeam, positionBetween);
       // laserSoundSrc = OldSoundManager.PlaySound(OldSoundManager.Sound.LaserBeam, OldSoundManager.Volume.EffectVolume, pitch, transform.position, false);
    }
    private void LateUpdate()
    {
        positionBetween = Utils.GetPositionBetween(Game_Manager.instance.player.transform.position, laserOriginTransform.position, 0.2f);
        if (!laserSoundSrc.Equals(default(SoundHandle)))
        {
            laserSoundSrc.SetPosition(positionBetween);

        }
    }

    private void OnDisable()
    {
        if (!laserSoundSrc.Equals(default(SoundHandle)))
        {
            laserSoundSrc.Stop();
            laserSoundSrc = default;

        }
    }
}
