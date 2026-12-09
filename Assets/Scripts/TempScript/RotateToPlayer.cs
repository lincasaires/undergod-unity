using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class RotateToPlayer : MonoBehaviour
{
    public float rotationSpeed = 2f;
    void Update()
    {
        // Calcule a direção do jogador em relação ao objeto
        Vector3 directionToPlayer = PlayerManager.instance.transform.position - transform.position;

        // Calcule o ângulo de rotação em graus
        float angle = Mathf.Atan2(directionToPlayer.y, directionToPlayer.x) * Mathf.Rad2Deg;

        // Interpole suavemente a rotação atual do objeto para o novo ângulo
        float smoothedAngle = Mathf.LerpAngle(transform.eulerAngles.z, angle, rotationSpeed * Time.deltaTime);
        transform.rotation = Quaternion.Euler(0, 0, smoothedAngle);

    }
}
