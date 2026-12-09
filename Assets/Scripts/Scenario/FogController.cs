using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class FogController : MonoBehaviour
{
    public GameObject fog;
    public SpriteRenderer fogSpriteRenderer;
    public Color[] colors;
    public float transitionTime = 60f;
    private int colorIndex;
    private int maxIndex;

    private void Start()
    {
        maxIndex = colors.Length;
        ChangeColor();
    }
    void ChangeColor()
    {
        colorIndex = colorIndex >= maxIndex ? 0 : colorIndex++;
        
        LeanTween.color(fog, colors[colorIndex], transitionTime).setEaseOutExpo().setOnComplete(ChangeColor);
    }
}
