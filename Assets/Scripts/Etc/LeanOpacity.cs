using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class LeanOpacity : MonoBehaviour
{
    public Image targetImage; // Arraste o componente Image da sua imagem aqui
    public float targetOpacity = 0.5f;
    public float duration = 1f;


  
    private void OnEnable()
    {

        StartFadeEffect(targetOpacity,duration);   
    }

    private void OnDisable()
    {
        float targetOpacity = 0f;
        float duration = 0.5f;
        StartFadeEffect(targetOpacity, duration);
    }

    public void StartFadeEffect(float targetOpacity, float duration)
    {
        //Debug.Log("Fade");
        // Use o LeanTween para alterar gradualmente a opacidade da imagem
        LeanTween.value(targetImage.gameObject, UpdateOpacity, targetImage.color.a, targetOpacity, duration)
            .setOnUpdate(UpdateOpacity)
            .setEase(LeanTweenType.linear).setIgnoreTimeScale(true);
        //Debug.Log("FadeF");
    }

    private void UpdateOpacity(float opacity)
    {
        //Debug.Log(opacity);
        // Atualize a opacidade da imagem
        Color newColor = targetImage.color;
        newColor.a = opacity;
        targetImage.color = newColor;
    }
}
