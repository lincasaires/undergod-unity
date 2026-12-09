using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public static class OldSoundManager
{
    public enum Sound
    {
        PlayerMove,
        PlayerJump,
        PlayerDoubleJump,
        PlayerGetHit,
        PlayerDie,
        PlayerAttack,
        EnemyGetHit,
        EnemyGetCriticalHit,
        EnemyDie,
        PlayerBlink,
        PlayerDash,
        PlayerLand,
        EnemyExplode,
        BulletLaunch,
        BulletExplode,
        LightningBolt,
        ShockWave,
        LaserBeam,
        KilledBossComemoration,
        HardLand,
        GrowSpikes,
        UiClick,
        UiPointerAbove,
        UiCardPopup,
        ItemTaken,
        LevelUp,
        IronHit,
        BleedingHit,
        BleedingCritHit,
        VampireSkill,
        CrossSkill,
    }
    public enum Volume
    {
        GeneralVolume,
        EffectVolume,
        AmbienceVolume,
        MusicVolume,
    }

    public static float maxAudioDistance = 500f;
    private static Dictionary<Sound, float> soundTimerDictionary;
    private static Dictionary<Sound, AudioPool> soundAudioPoolDictionary;
    private static Dictionary<Volume, float> volumeDictionary;




    public static void Initialize()
    {
        soundTimerDictionary = new Dictionary<Sound, float>();
        soundTimerDictionary[Sound.PlayerMove] = 0f;
        soundTimerDictionary[Sound.EnemyGetHit] = 0f;
        soundTimerDictionary[Sound.EnemyGetCriticalHit] = 0f;
        soundTimerDictionary[Sound.EnemyDie] = 0f;
        soundTimerDictionary[Sound.BulletLaunch] = 0f;
        soundTimerDictionary[Sound.LightningBolt] = 0f;
        soundTimerDictionary[Sound.LaserBeam] = 0f;
        soundTimerDictionary[Sound.BulletExplode] = 0f;
        soundTimerDictionary[Sound.EnemyExplode] = 0f;
        soundTimerDictionary[Sound.IronHit] = 0f;
        soundTimerDictionary[Sound.BleedingHit] = 0f;
        soundTimerDictionary[Sound.BleedingCritHit] = 0f;
        soundTimerDictionary[Sound.VampireSkill] = 0f;

        soundAudioPoolDictionary = new Dictionary<Sound, AudioPool>();
        FillSoundAudioPoolDictionary();

        volumeDictionary = new Dictionary<Volume, float>();
        volumeDictionary[Volume.GeneralVolume] = PlayerPrefs.GetFloat(Volume.GeneralVolume.ToString(), .5f);//.5f;
        volumeDictionary[Volume.EffectVolume] = PlayerPrefs.GetFloat(Volume.EffectVolume.ToString(), .5f);
        volumeDictionary[Volume.AmbienceVolume] = PlayerPrefs.GetFloat(Volume.AmbienceVolume.ToString(), .5f);
        volumeDictionary[Volume.MusicVolume] = PlayerPrefs.GetFloat(Volume.MusicVolume.ToString(), .1f);
        SoundStatic.instance.GeneralVolumeSlider.value = volumeDictionary[Volume.GeneralVolume];
        SoundStatic.instance.EffectVolumeSlider.value = volumeDictionary[Volume.EffectVolume];
        SoundStatic.instance.AmbienceVolumeSlider.value = volumeDictionary[Volume.AmbienceVolume];
        SoundStatic.instance.MusicVolumeSlider.value = volumeDictionary[Volume.MusicVolume];
    }

    public static GameObject PlaySound(Sound sound, Volume volumeType, Vector3 position)
    {
        if (CanPlaySound(sound))
        {
            AudioPool audioPool = soundAudioPoolDictionary[sound];

            GameObject soundGameObject = audioPool.GetPooledAudio();
            if (soundGameObject != null && (!soundGameObject.GetComponent<AudioSourceActivator>().batchAudio || SpatialPartition2D.Instance.AudioPartitionIsAvailable(position)))
            {

                soundGameObject.transform.position = position;
                soundGameObject.SetActive(true);

                AudioSource audioSource = soundGameObject.GetComponent<AudioSource>();
                //audioSource.maxDistance = 100f;
                audioSource.spatialBlend = 1f;
                //audioSource.pitch = 1;
                audioSource.rolloffMode = AudioRolloffMode.Linear;
                audioSource.dopplerLevel = 0f;
                audioSource.volume = volumeDictionary[volumeType] * volumeDictionary[Volume.GeneralVolume];
                audioSource.Play();
                return soundGameObject;

            }



        }
        return null;
    }
    public static float GetVolume(Volume volumeType)
    {
        return volumeDictionary[volumeType] * volumeDictionary[Volume.GeneralVolume];
    }

    public static GameObject PlaySound(Sound sound, Volume volumeType, float pitch, Vector3 position, bool disableWhenFinish)
    {
        if (CanPlaySound(sound))
        {
            AudioPool audioPool = soundAudioPoolDictionary[sound];//GetAudioPool(sound);
            GameObject soundGameObject = audioPool.GetPooledAudio();
            if (soundGameObject != null)
            {
                soundGameObject.transform.position = position;
                soundGameObject.SetActive(true);

                AudioSource audioSource = soundGameObject.GetComponent<AudioSource>();
                //audioSource.maxDistance = 100f;
                audioSource.spatialBlend = 1f;
                audioSource.pitch = pitch;
                audioSource.rolloffMode = AudioRolloffMode.Linear;
                audioSource.dopplerLevel = 0f;
                audioSource.volume = volumeDictionary[volumeType] * volumeDictionary[Volume.GeneralVolume];
                audioSource.Play();
                return soundGameObject;

            }

        }
        return null;
    }
    public static GameObject Play2DSound(Sound sound, Volume volumeType, bool disableWhenFinish)
    {
        if (CanPlaySound(sound))
        {
            AudioPool audioPool = soundAudioPoolDictionary[sound];
            GameObject soundGameObject = audioPool.GetPooledAudio();
            if (soundGameObject != null)
            {
                soundGameObject.transform.position = Game_Manager.instance.player.transform.position;
                soundGameObject.SetActive(true);

                AudioSource audioSource = soundGameObject.GetComponent<AudioSource>();
                //audioSource.maxDistance = 100f;
                audioSource.spatialBlend = 0f;
                audioSource.pitch = 1;
                audioSource.rolloffMode = AudioRolloffMode.Linear;
                audioSource.dopplerLevel = 0f;
                audioSource.volume = volumeDictionary[volumeType] * volumeDictionary[Volume.GeneralVolume];
                audioSource.Play();
                return soundGameObject;

            }

        }
        return null;
    }
    public static GameObject Play2DSound(Sound sound, Volume volumeType, float pitch, bool disableWhenFinish)
    {
        if (CanPlaySound(sound))
        {
            AudioPool audioPool = soundAudioPoolDictionary[sound];
            GameObject soundGameObject = audioPool.GetPooledAudio();
            if (soundGameObject != null)
            {
                soundGameObject.transform.position = Game_Manager.instance.player.transform.position;
                soundGameObject.SetActive(true);

                AudioSource audioSource = soundGameObject.GetComponent<AudioSource>();
                //audioSource.maxDistance = 100f;
                audioSource.pitch = pitch;
                audioSource.spatialBlend = 0f;
                audioSource.rolloffMode = AudioRolloffMode.Linear;
                audioSource.dopplerLevel = 0f;
                audioSource.volume = volumeDictionary[volumeType] * volumeDictionary[Volume.GeneralVolume];
                audioSource.Play();
                return soundGameObject;

            }

        }
        return null;
    }
    public static void ForceDisableSoundObj(GameObject soundObj, bool stopAudioSource)
    {
        if (soundObj != null && soundObj.activeSelf)
        {
            if (stopAudioSource)
            {
                soundObj.GetComponent<AudioSource>().Stop();

            }
            soundObj.SetActive(false);
        }
    }
    public static void ChangeVolume(Volume volume, float value)
    {
        volumeDictionary[volume] = value;
        PlayerPrefs.SetFloat(volume.ToString(), value);
    }
    public static void UpdateVolume(Volume volume, AudioSource sound)
    {
        sound.volume = volumeDictionary[volume] * volumeDictionary[Volume.GeneralVolume];
    }
    public static void UpdateVolume(Volume volume, float offSetVolume, AudioSource sound)
    {
        sound.volume = (volumeDictionary[volume] * volumeDictionary[Volume.GeneralVolume]) + offSetVolume;
    }
    public static void UpdateVolume(Volume volume, float offSetVolume, float volumeDivisor, AudioSource sound)
    {
        sound.volume = ((volumeDictionary[volume] * volumeDictionary[Volume.GeneralVolume]) / volumeDivisor) + offSetVolume;
    }
    public static void PauseOrPlayListener(bool pause)
    {
        AudioListener.pause = pause;
    }
    public static void PauseOrPlaySounds(bool pause)
    {
        foreach (SoundStatic.SoundAudioClip soundAudioClip in SoundStatic.instance.soundAudioClipArray)
        {
            if (pause)
                soundAudioClip.audioPool.PauseAllPooledAudio();
            else
                soundAudioClip.audioPool.UnPauseAllPooledAudio();
        }

    }

    private static void FillSoundAudioPoolDictionary()
    {
        foreach (SoundStatic.SoundAudioClip soundAudioClip in SoundStatic.instance.soundAudioClipArray)
        {
            soundAudioPoolDictionary[soundAudioClip.sound] = soundAudioClip.audioPool;
        }
    }

    
    #region  CanPlaySoundFunction
    private static bool CanPlaySound(Sound sound)
    {
        switch (sound)
        {
            default: return true;
            case Sound.PlayerMove:
                if (soundTimerDictionary.ContainsKey(sound))
                {
                    float lastTimePlayed = soundTimerDictionary[sound];
                    float playerMoveTimerMax = .3f;
                    if (lastTimePlayed + playerMoveTimerMax < Time.time)
                    {
                        soundTimerDictionary[sound] = Time.time;
                        return true;
                    }
                    else
                    {
                        return false;
                    }
                }
                else
                {
                    return true;
                }
            //break;
            case Sound.EnemyGetHit:
                //if (soundTimerDictionary.ContainsKey(sound))
                //{
                //    float lastTimePlayed = soundTimerDictionary[sound];
                //    float timerMax = .03f;
                //    if (lastTimePlayed + timerMax < Time.time)
                //    {
                //        soundTimerDictionary[sound] = Time.time;
                //        return true;
                //    }
                //    else
                //    {
                //        return false;
                //    }
                //}
                //else
                //{
                    return true;
                //}
            //break;
            case Sound.EnemyGetCriticalHit:
                //if (soundTimerDictionary.ContainsKey(sound))
                //{
                //    float lastTimePlayed = soundTimerDictionary[sound];
                //    float timerMax = .03f;
                //    if (lastTimePlayed + timerMax < Time.time)
                //    {
                //        soundTimerDictionary[sound] = Time.time;
                //        return true;
                //    }
                //    else
                //    {
                //        return false;
                //    }
                //}
                //else
                //{
                    return true;
                //}
            //break;
            case Sound.EnemyDie:
                if (soundTimerDictionary.ContainsKey(sound))
                {
                    float lastTimePlayed = soundTimerDictionary[sound];
                    float timerMax = .05f;
                    if (lastTimePlayed + timerMax < Time.time)
                    {
                        soundTimerDictionary[sound] = Time.time;
                        return true;
                    }
                    else
                    {
                        return false;
                    }
                }
                else
                {
                    return true;
                }
            //break;
            case Sound.BulletLaunch:
                if (soundTimerDictionary.ContainsKey(sound))
                {
                    float lastTimePlayed = soundTimerDictionary[sound];
                    float timerMax = .05f;
                    if (lastTimePlayed + timerMax < Time.time)
                    {
                        soundTimerDictionary[sound] = Time.time;
                        return true;
                    }
                    else
                    {
                        return false;
                    }
                }
                else
                {
                    return true;
                }
            //break;
            case Sound.LightningBolt:
                if (soundTimerDictionary.ContainsKey(sound))
                {
                    float lastTimePlayed = soundTimerDictionary[sound];
                    float timerMax = .5f;
                    if (lastTimePlayed + timerMax < Time.time)
                    {
                        soundTimerDictionary[sound] = Time.time;
                        return true;
                    }
                    else
                    {
                        return false;
                    }
                }
                else
                {
                    return true;
                }
            //break;
            case Sound.LaserBeam:
                if (soundTimerDictionary.ContainsKey(sound))
                {
                    float lastTimePlayed = soundTimerDictionary[sound];
                    float timerMax = .03f;
                    if (lastTimePlayed + timerMax < Time.time)
                    {
                        soundTimerDictionary[sound] = Time.time;
                        return true;
                    }
                    else
                    {
                        return false;
                    }
                }
                else
                {
                    return true;
                }
            //break;
            case Sound.BulletExplode:
                if (soundTimerDictionary.ContainsKey(sound))
                {
                    float lastTimePlayed = soundTimerDictionary[sound];
                    float timerMax = .03f;
                    if (lastTimePlayed + timerMax < Time.time)
                    {
                        soundTimerDictionary[sound] = Time.time;
                        return true;
                    }
                    else
                    {
                        return false;
                    }
                }
                else
                {
                    return true;
                }
            //break;
            case Sound.EnemyExplode:
                if (soundTimerDictionary.ContainsKey(sound))
                {
                    float lastTimePlayed = soundTimerDictionary[sound];
                    float timerMax = .01f;
                    if (lastTimePlayed + timerMax < Time.time)
                    {
                        soundTimerDictionary[sound] = Time.time;
                        return true;
                    }
                    else
                    {
                        return false;
                    }
                }
                else
                {
                    return true;
                }
            //break;
            case Sound.IronHit:
                if (soundTimerDictionary.ContainsKey(sound))
                {
                    float lastTimePlayed = soundTimerDictionary[sound];
                    float timerMax = .1f;
                    if (lastTimePlayed + timerMax < Time.time)
                    {
                        soundTimerDictionary[sound] = Time.time;
                        return true;
                    }
                    else
                    {
                        return false;
                    }
                }
                else
                {
                    return true;
                }
            //break;
            case Sound.BleedingHit:
                if (soundTimerDictionary.ContainsKey(sound))
                {
                    float lastTimePlayed = soundTimerDictionary[sound];
                    float timerMax = .05f;
                    if (lastTimePlayed + timerMax < Time.time)
                    {
                        soundTimerDictionary[sound] = Time.time;
                        return true;
                    }
                    else
                    {
                        return false;
                    }
                }
                else
                {
                    return true;
                }
            //break;
            case Sound.BleedingCritHit:
                if (soundTimerDictionary.ContainsKey(sound))
                {
                    float lastTimePlayed = soundTimerDictionary[sound];
                    float timerMax = .05f;
                    if (lastTimePlayed + timerMax < Time.time)
                    {
                        soundTimerDictionary[sound] = Time.time;
                        return true;
                    }
                    else
                    {
                        return false;
                    }
                }
                else
                {
                    return true;
                }
            //break;
            case Sound.VampireSkill:
                if (soundTimerDictionary.ContainsKey(sound))
                {
                    float lastTimePlayed = soundTimerDictionary[sound];
                    float timerMax = .05f;
                    if (lastTimePlayed + timerMax < Time.time)
                    {
                        soundTimerDictionary[sound] = Time.time;
                        return true;
                    }
                    else
                    {
                        return false;
                    }
                }
                else
                {
                    return true;
                }
                //break;
        }

    }
    #endregion
}
