using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class HubAudioManager : MonoBehaviour
{
    [Header("OpeningMusicStuff")]
    public AudioSource hubMusic;
    public AudioSource[] audiosToPause;
    public Image muteAudioButtonImg;
    public Sprite mutedSprite;
    public Sprite unMutedSprite;
    private bool isMuted = false;





    
    private void Start()
    {
        if (PlayerPrefs.GetInt("HubMuteAudio", 0) == 1)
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
        //hubMusic.Pause();
        foreach (AudioSource audio in audiosToPause)
        {
            audio.Pause();
        }
        muteAudioButtonImg.sprite = mutedSprite;
        PlayerPrefs.SetInt("HubMuteAudio", 1);
    }
    private void UnMuteMusic()
    {
        isMuted = false;
        //hubMusic.Play();
        foreach (AudioSource audio in audiosToPause)
        {
            audio.Play();
        }
        muteAudioButtonImg.sprite = unMutedSprite;
        PlayerPrefs.SetInt("HubMuteAudio", 0);
    }
}
