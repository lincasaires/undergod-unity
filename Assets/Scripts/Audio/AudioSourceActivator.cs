using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class AudioSourceActivator : MonoBehaviour
{
    private AudioSource audioSource;
    public float minAudioDuration = 0.1f;
    public float minAudioCountdown = 0f;
    public bool batchAudio = false;
    private void Start()
    {
        audioSource = GetComponent<AudioSource>();
    }
    private void OnDisable()
    {
        minAudioCountdown = 0f;
        if (batchAudio)
        {
            SpatialPartition2D.Instance.RemoveAudioPool(transform.position);

        }
    }
    private void OnEnable()
    {
        minAudioCountdown = 0f;
    }
    private void LateUpdate()
    {
        if (CanDisableAudio())
        {
            gameObject.SetActive(false);
            minAudioCountdown = 0f;
        }
    }
    private bool CanDisableAudio()
    {
        minAudioCountdown += Time.deltaTime;
        return (minAudioCountdown >= minAudioDuration && !audioSource.isPlaying);
    }
}
