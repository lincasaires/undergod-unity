using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class RotateToMouse : MonoBehaviour
{
     void Update()
    {
        // Obtém a posição do mouse em relação à câmera
        

        // Calcula a direção do mouse em relação ao jogador
        Vector2 direction = PlayerController.instance.mousePos - transform.position;

        // Calcula o ângulo em graus
        float angle = Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg;

        // Rotaciona o jogador para o ângulo calculado
        transform.rotation = Quaternion.AngleAxis(angle, Vector3.forward);
    }
}
