using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class AudioPool : MonoBehaviour
{
    private List<GameObject> pooledAudios = new List<GameObject>();
    public int amountToPool = 20;
    public bool canBePaused = true;
    public float pitchIncrement = 0;
    private float inicialPitch = 1;

    //public Queue<GameObject> audiosQueue = new Queue<GameObject>();

    [SerializeField] private GameObject[] audioPrefabArray;

    private void Start()
    {
        PoolMore(amountToPool);

    }

    public void PoolMore(int qntToPool)
    {
        for (int i = 0; i < qntToPool; i++)
        {
            for (int j = 0; j < audioPrefabArray.Length; j++)
            {
                GameObject obj = Instantiate(audioPrefabArray[j], transform);
                obj.SetActive(false);
                obj.GetComponent<AudioSource>().pitch = inicialPitch;
                inicialPitch += pitchIncrement;
                pooledAudios.Add(obj);

            }
        }
    }

    public GameObject GetPooledAudio()
    {
        for (int i = 0; i < pooledAudios.Count; i++)
        {
            if (!pooledAudios[i].activeInHierarchy)
            {

                return pooledAudios[i];
            }
        }
        //PauseAllPooledAudio();
        if (FreeAnAudio())
        {
            return GetPooledAudio();

        }
        return null;
    }

    private bool FreeAnAudio()
    {
        GameObject audioToSetFree = GetOlderAudioPlaying();
        //GameObject audioToSetFree = audiosQueue.Dequeue();
        if (audioToSetFree != null)
        {
            ResetAnAudio(audioToSetFree);
            return true;

        }
        return false;
    }

    private GameObject GetOlderAudioPlaying()
    {
        float higherTime = 0;
        GameObject higherAudioObj = null;
        foreach (GameObject audioObj in pooledAudios)
        {
            if (audioObj.activeInHierarchy)
            {

                float audioTime = GetAudioTime(audioObj);
                if (audioTime > higherTime)
                {
                    higherTime = audioTime;
                    higherAudioObj = audioObj;
                }
            }
        }
        return higherAudioObj;
    }
    private GameObject GetFartherAudioFromPlayer()
    {
        float fartherOneDistance = 0;
        float distance = 0;
        GameObject fartherAudioObj = null;
        foreach (GameObject audioObj in pooledAudios)
        {
            if (audioObj.GetComponent<AudioSource>().isPlaying)
            {
                distance = GetAudioDistanceFromPlayer(audioObj);
                if (distance > fartherOneDistance)
                {
                    fartherOneDistance = distance;
                    fartherAudioObj = audioObj;
                }

            }
        }
        return fartherAudioObj;
    }
    private float GetAudioDistanceFromPlayer(GameObject audio)
    {
        return Vector2.Distance(audio.transform.position, Game_Manager.instance.player.transform.position);
    }
    private bool AudioIsTooDistant(GameObject audio)
    {
        return Vector2.Distance(audio.transform.position, Game_Manager.instance.player.transform.position) > OldSoundManager.maxAudioDistance;
    }
    private float GetAudioTime(GameObject audio)
    {
        return audio.GetComponent<AudioSource>().time;
    }

    private void ResetAnAudio(GameObject audio)
    {
        try
        {

            audio.GetComponent<AudioSource>().Stop();
            audio.SetActive(false);
        }
        catch (System.Exception)
        {

            throw;
        }
    }
    public void PauseAllPooledAudio()
    {
        if (canBePaused)
        {
            for (int i = 0; i < pooledAudios.Count; i++)
            {
                if (pooledAudios[i].activeInHierarchy)
                {
                    pooledAudios[i].GetComponent<AudioSource>().volume = 0;
                    pooledAudios[i].GetComponent<AudioSource>().Pause();
                }
            }

        }
    }
    public void UnPauseAllPooledAudio()
    {
        if (canBePaused)
        {
            for (int i = 0; i < pooledAudios.Count; i++)
            {
                if (pooledAudios[i] != null && pooledAudios[i].activeInHierarchy)
                {
                    pooledAudios[i].GetComponent<AudioSource>().Play();
                }
            }
        }
    }


}
