using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class StartMenuAudioManager : MonoBehaviour
{
    [Header("OpeningMusicStuff")]
    public AudioSource openingMusic;
    public AudioSource[] audiosToPause;
    public Image muteAudioButtonImg;
    public Sprite mutedSprite;
    public Sprite unMutedSprite;
    private bool isMuted = false;

    
    


    
    private void Start()
    {
        if(PlayerPrefs.GetInt("StartMenuMuteAudio", 0) == 1)
        {
            MuteMusic();
        }
        else
        {
            UnMuteMusic();
        }
        
    }

    public void MuteButtonOnPress()
    {
        if (!isMuted)
        {
            MuteMusic();
        }
        else
        {
            UnMuteMusic();
        }
    }
    private void MuteMusic()
    {
        isMuted = true;
        //openingMusic.Pause();
        foreach(AudioSource audio in audiosToPause)
        {
            audio.Pause();
        }
        muteAudioButtonImg.sprite = mutedSprite;
        PlayerPrefs.SetInt("StartMenuMuteAudio", 1);
    }

    private void UnMuteMusic()
    {
        isMuted = false;
        //openingMusic.Play();
        foreach (AudioSource audio in audiosToPause)
        {
            audio.Play();
        }
        muteAudioButtonImg.sprite = unMutedSprite;
        PlayerPrefs.SetInt("StartMenuMuteAudio", 0);
    }
}
