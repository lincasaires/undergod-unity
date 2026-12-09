using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class SoundStatic : MonoBehaviour
{
    public static SoundStatic instance;

    public Slider GeneralVolumeSlider;
    public Slider EffectVolumeSlider;
    public Slider AmbienceVolumeSlider;
    public Slider MusicVolumeSlider;
    private void Awake() {
        if (instance == null){
            instance = this;
        }
    }

    public SoundAudioClip[] soundAudioClipArray;
    [System.Serializable]
    public class SoundAudioClip{
        public OldSoundManager.Sound sound;
        public AudioPool audioPool;
    }

    

    
    public void DisableSoundObject(GameObject soundGameObject, AudioSource audioSource){
    }
   


    private IEnumerator WaitAndDisable(GameObject soundGameObject, AudioSource audioSource)
    {
        while (audioSource.isPlaying)
        {
            yield return null; // Espera um frame
        }
            soundGameObject.SetActive(false);
    }
}
