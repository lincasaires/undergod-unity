using System.Collections;
using System.Collections.Generic;
using UnityEngine;


public class FollowAny : MonoBehaviour
{
    public Transform target; // O objeto que será seguido
    public float smoothSpeed = 0.125f; // A velocidade de suavização
    public Vector3 offset; // O deslocamento do objeto em relação ao alvo

    void LateUpdate()
    {
        if (target != null)
        {
            // Posição desejada com o deslocamento
            Vector3 desiredPosition = target.position + offset;

            // Suaviza a transição para a posição desejada
            Vector3 smoothedPosition = Vector3.Lerp(transform.position, desiredPosition, smoothSpeed);

            // Atualiza a posição do objeto
            transform.position = smoothedPosition;
        }
    }
}

