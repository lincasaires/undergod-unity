using System.Collections;
using System.Collections.Generic;
using Unity.Mathematics;
using UnityEngine;

public class ObliterateProjectileActivator : MonoBehaviour
{
    public float speed = 10f; // Velocidade da bala
    [HideInInspector]public Vector3 targetPosition;
    public Transform originTransform;
    public int projectileRadius = 50;
    //public bool shootRandomAround = true;

    void Start()
    {
        // Obtém a posição do mouse na tela e converte para coordenadas de mundo
        //Vector3 mousePosition = Camera.main.ScreenToWorldPoint(Input.mousePosition);
        //mousePosition.z = 0f; // Z deve ser 0 para 2D

        // Define a posição alvo como a posição do mouse
        //if (shootRandomAround)
        //{
        //    targetPosition = (Vector2)transform.position + Random.insideUnitCircle * 10;
        //}
        //else
        //{
        if (targetPosition == null)
        {

            targetPosition = PlayerController.instance.mousePos;
        }

        // }
    }
    private void OnEnable()
    {
        float2 float2TargetPosition = new float2(targetPosition.x, targetPosition.y);
        float2 float2TransformPosition = new float2(originTransform.position.x, originTransform.position.y);
        float radius = projectileRadius * PlayerManager.instance.obliterateExtraSize;
        EnemySimulationWorld.Instance.RegisterCapsulePercentBetween(float2TransformPosition, float2TargetPosition, radius, 1, 1);

    }

    void Update()
    {
        if (transform.position == targetPosition)
        {
            gameObject.SetActive(false);
            Destroy(gameObject, 3);
        }
        else
        {
            transform.position = Vector3.MoveTowards(transform.position, targetPosition, speed * Time.deltaTime);

        }
    }

    void OnDrawGizmos()
    {
        Gizmos.color = Color.red;

        Gizmos.DrawWireSphere(
            transform.position,
            projectileRadius
        );
    }
}

