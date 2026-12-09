using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class SoundVolumeUpdater : MonoBehaviour
{
    public AudioSource[] GeneralAudios;
    public AudioSource[] EffectAudios;
    public AudioSource[] AmbienceAudios;
    public AudioSource[] MusicAudios;
    public bool disableOnPause = false;
    [Range(-1f,1f)]
    public float offsetVolume = 0f;
    [Range(1f,5f)]
    public float volumeDivisor = 1f;
    

    private void LateUpdate() {
        UpdateAllVolumes();
        if(PlayerManager.instance.isDead){
            gameObject.SetActive(false);
        }
        if (disableOnPause && Game_Manager.instance.isPaused)
        {
            StopAllAudios();
        }
    }
    private void StopAllAudios()
    {
        StopAudio(GeneralAudios);
        StopAudio(EffectAudios);
        StopAudio(AmbienceAudios);
        StopAudio(MusicAudios);
    }
    private void StopAudio(AudioSource[] audioSources)
    {
        if (audioSources != null)
        {
            for (int i = 0; i < audioSources.Length; i++)
            {
                audioSources[i].Pause();
            }
        }

    }
    private void UpdateAllVolumes()
    {
        UpdateVolumes(OldSoundManager.Volume.GeneralVolume, GeneralAudios);
        UpdateVolumes(OldSoundManager.Volume.EffectVolume, EffectAudios);
        UpdateVolumes(OldSoundManager.Volume.AmbienceVolume, AmbienceAudios);
        UpdateVolumes(OldSoundManager.Volume.MusicVolume, MusicAudios);

    }
    private void UpdateVolumes(OldSoundManager.Volume volume,AudioSource[] audioSources)
    {
        if(audioSources != null){
            for(int i =0; i<audioSources.Length; i++){
                OldSoundManager.UpdateVolume(volume,offsetVolume,volumeDivisor,audioSources[i]);
            }
        }
    }
}
