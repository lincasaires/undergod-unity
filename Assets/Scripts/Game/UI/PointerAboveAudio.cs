using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;

public class PointerAboveAudio : MonoBehaviour, IPointerEnterHandler
{
    public AudioSource audioToPlay;
    public void OnPointerEnter(PointerEventData eventData)
    {
        audioToPlay.Play();
    }
    
}
