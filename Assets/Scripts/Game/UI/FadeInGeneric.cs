using System.Collections;
using UnityEngine;
using UnityEngine.UI;

public class FadeInGeneric : MonoBehaviour
{
    [Header("UI (Image, TMP_Text, RawImage...)")]
    [SerializeField] private Graphic[] graphics;

    [Header("Sprites")]
    [SerializeField] private SpriteRenderer[] spriteRenderers;

    [Header("Fade")]
    [SerializeField] private float duration = 1f;
    [SerializeField] private float delay = 0f;

    [Range(0f, 1f)]
    [SerializeField] private float initialAlpha = 0f;

    [Range(0f, 1f)]
    [SerializeField] private float targetAlpha = 1f;

    [SerializeField] private bool ignoreTimeScale = true;

    private Coroutine fadeRoutine;

    private void OnEnable()
    {
        if (fadeRoutine != null)
            StopCoroutine(fadeRoutine);

        LeanTween.cancel(gameObject);

        SetAlpha(initialAlpha);

        fadeRoutine = StartCoroutine(FadeRoutine());
    }

    private void OnDisable()
    {
        LeanTween.cancel(gameObject);

        if (fadeRoutine != null)
            StopCoroutine(fadeRoutine);
    }

    private IEnumerator FadeRoutine()
    {
        if (delay > 0f)
        {
            if (ignoreTimeScale)
                yield return new WaitForSecondsRealtime(delay);
            else
                yield return new WaitForSeconds(delay);
        }

        LeanTween.value(gameObject, initialAlpha, targetAlpha, duration)
            .setIgnoreTimeScale(ignoreTimeScale)
            .setOnUpdate(SetAlpha);
    }

    private void SetAlpha(float alpha)
    {
        if (graphics != null)
        {
            for (int i = 0; i < graphics.Length; i++)
            {
                if (graphics[i] == null)
                    continue;

                Color c = graphics[i].color;
                c.a = alpha;
                graphics[i].color = c;
            }
        }

        if (spriteRenderers != null)
        {
            for (int i = 0; i < spriteRenderers.Length; i++)
            {
                if (spriteRenderers[i] == null)
                    continue;

                Color c = spriteRenderers[i].color;
                c.a = alpha;
                spriteRenderers[i].color = c;
            }
        }
    }
}