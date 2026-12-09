using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Boss7_LaserBeam : MonoBehaviour
{
    private GameObject laserBeamAudioObj;
    private void OnEnable() {
        laserBeamAudioObj = OldSoundManager.PlaySound(OldSoundManager.Sound.LaserBeam, OldSoundManager.Volume.EffectVolume, transform.position);
    }
    private void OnDisable() {
        laserBeamAudioObj.GetComponent<AudioSource>().Stop();
        laserBeamAudioObj.SetActive(false);
    }
}
