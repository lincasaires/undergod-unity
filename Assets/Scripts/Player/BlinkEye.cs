using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BlinkEye : MonoBehaviour
{
    private Vector3 originalScale;

    void Start()
    {
        originalScale = transform.localScale;
        InvokeRepeating(nameof(TryScale), 3f, 3f); // chama a cada 3 segundos
    }

    void TryScale()
    {
        float chance = Random.value; // valor entre 0 e 1
        if (chance <= 0.3f) // 30% de chance
        {
            // Reduz escala Y para 0.1 em 0.5s
            LeanTween.scaleY(gameObject, 0.05f, 0.2f)
                .setOnComplete(() =>
                {
                    // Volta para escala original em 0.3s
                    LeanTween.scale(gameObject, originalScale, 0.1f);
                });
        }
    }

}
