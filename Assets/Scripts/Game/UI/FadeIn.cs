using System.Collections;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class FadeIn : MonoBehaviour
{
    public Image image;
    public TextMeshProUGUI text;
    public float duration = 1.0f;
    public float delay = 0f;
    public float inicialAlpha = 0f;
    public float maxAlpha = 1f;

    public bool ignoreTimeScale = true;


    private void OnEnable()
    {
        
        if (image != null)
        {
            StartCoroutine(FadeInImageCoroutine(delay));
        }
        if (text != null)
        {
            StartCoroutine(FadeInTextCoroutine(delay));
        }
    }
    private IEnumerator FadeInImageCoroutine(float delay)
    {
        
        // Set the starting opacity to 0
        Color startColor = image.color;
        startColor.a = inicialAlpha;
        image.color = startColor;

        yield return new WaitForSecondsRealtime(delay);

        LeanTween.value(gameObject, inicialAlpha, maxAlpha, duration)
            .setOnUpdate((float value) =>
            {
                // Update the image's opacity
                Color color = image.color;
                color.a = value;
                image.color = color;
            }).setIgnoreTimeScale(ignoreTimeScale);
    }
     private IEnumerator FadeInTextCoroutine(float delay)
    {
        // Set the starting opacity to 0
        Color startColor = text.color;
        startColor.a = inicialAlpha;
        text.color = startColor;

        yield return new WaitForSecondsRealtime(delay);

        LeanTween.value(gameObject, inicialAlpha, maxAlpha, duration)
            .setOnUpdate((float value) =>
            {
                // Update the image's opacity
                Color color = text.color;
                color.a = value;
                text.color = color;
            }).setIgnoreTimeScale(ignoreTimeScale);
    }
}