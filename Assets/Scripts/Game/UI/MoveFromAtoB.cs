using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MoveFromAtoB : MonoBehaviour
{
    public Vector3 fromPosition;
    public Vector3 toPosition;
    public float duration = 2f;
    public float delay = 0f;
    private RectTransform rectTransform;

    private void OnEnable() {
        rectTransform = GetComponent<RectTransform>();
        rectTransform.anchoredPosition = fromPosition;


        // Move o objeto com LeanTween
        LeanTween.move(rectTransform, toPosition, duration).setEase(LeanTweenType.easeInOutSine).setIgnoreTimeScale(true).setDelay(delay);
        
    }
 
    
  
}
