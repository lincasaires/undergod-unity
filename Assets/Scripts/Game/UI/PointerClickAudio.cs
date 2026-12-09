using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;

public class PointerClickAudio : MonoBehaviour, IPointerClickHandler
{
    public AudioSource pointerClickAudio;
    public void OnPointerClick(PointerEventData eventData)
    {
        pointerClickAudio.Play();
    }

    
}
