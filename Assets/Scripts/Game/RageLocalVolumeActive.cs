using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

public class RageLocalVolumeActive : MonoBehaviour
{
    public Volume volume;
    public float targetWeight = 1f;
    public float duration = 2f;

    private void Start()
    {
        if (volume == null)
        {
            // Se o Volume não estiver atribuído, encontre-o no objeto atual
            volume = GetComponent<Volume>();
        }
        volume.weight = 0f;
        // Chamar a função para aumentar gradativamente o weight utilizando LeanTween
    }

    private void OnEnable() {
        IncreaseWeightOverTime();
        
    }

    private void IncreaseWeightOverTime()
    {
        float startWeight = 0f;

        // Utilizar LeanTween para criar uma animação gradual do weight
        LeanTween.value(gameObject, startWeight, targetWeight, duration)
            .setOnUpdate((float value) =>
            {
                // Atualizar o weight do Volume a cada quadro
                volume.weight = value;
            })
            .setOnComplete(() =>
            {
                // Certificar-se de que o valor final seja exatamente o targetWeight
                volume.weight = targetWeight;
            });
    }
}
