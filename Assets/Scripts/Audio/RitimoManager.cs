using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class RitimoManager : MonoBehaviour
{
    public static RitimoManager instance;

    public AudioSource audioSource;
    public float defaultMusicBpm = 102.95f;
    public float bossMusicBpm = 102.95f;
    public float loopTime = 495f;
    public float climaxTime = 5;//390f;
    private float beatTime;
    private float lastTime;
    private float[] nextBeatTimes = new float[10];
    public static float[] RitimoSpeeds = new float[10];
    //public bool climax = false;
    public int speedIndex = 5;

    private void Awake()
    {
        if (instance == null)
        {
            instance = this;
        }
    }

    private void Start()
    {
        SetBeatTime(defaultMusicBpm);
    }

    //private void LateUpdate()
    //{
    //    for (int i = 0; i < RitimoSpeeds.Length-1; i++)
    //    {
    //        if(audioSource.time > nextBeatTimes[i])
    //        {
    //            nextBeatTimes[i] += beatTime * (1 + i);
    //            LeanRitimo(i);
    //            if (i == speedIndex)
    //            {
    //                RitimoAction();

    //            }
    //        }
    //    }
    //    CheckClimaxTime();
    //    CheckMusicFinished();
    //}
   

    void CheckClimaxTime()
    {
            // Verifica se o tempo atual é menor que o tempo anterior
            if (audioSource.time > climaxTime)
            {
                speedIndex = 0;
            }

    }
    void CheckMusicFinished()
    {
            // Verifica se o tempo atual é menor que o tempo anterior
            if (audioSource.time < lastTime)
            {
                // Um loop foi concluído
                ResetBeatTimes();
                audioSource.time = loopTime;
            }
            lastTime = audioSource.time;

    }
    void ResetBeatTimes()
    {
        for (int i = 0; i < nextBeatTimes.Length-1; i++)
        {
            nextBeatTimes[i] = loopTime;
        }
    }
    public void SetMusic()
    {
        //setmusic stuff
    }
    public void SetBeatTime(float bpm)
    {
        beatTime = 60 / bpm;
    }
    private void LeanRitimo(int index)
    {
        LeanTween.value(gameObject, 10, 0f, beatTime * (0.9f + index)).setEaseOutQuint().setOnUpdate((float value) => { RitimoSpeeds[index] = value; }).setIgnoreTimeScale(true);
    }

    int indexTest = 1;
    private void RitimoAction()
    {
        //EnemyPoolManager.instance.InvertAllEnemiesAnchor();
        indexTest++;
    }

}
