using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Slash : MonoBehaviour
{
    public static Slash instance;
    


  
    void Awake(){
        if (instance == null){
            instance = this;
        }
    }
    

    public void UpdateSlashAngle()
    {
        if (!Input.GetMouseButtonDown(0)){ // verifica se o botão esquerdo do mouse foi clicado
            
            // Obtém a posição do mouse na tela
            Vector3 mousePos = Input.mousePosition;

            // Converte a posição do mouse na tela em uma posição no mundo 2D
            Vector3 mouseWorldPos = Game_Manager.instance.mainCamera.ScreenToWorldPoint(new Vector3(mousePos.x, mousePos.y,0f));

            // Obtém a direção do mouse em relação ao objeto
            Vector2 direction = (Vector2)(mouseWorldPos - transform.position);

            // Normaliza a direção
            direction.Normalize();

            // Calcula o ângulo da rotação em graus
            float angle = Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg;

            // Aplica a rotação ao objeto
            transform.rotation = Quaternion.AngleAxis(angle, Vector3.forward);
        }
    }
    public void ShakeCamera()
    {
        CameraManager.instance.ShakeCamera(5, 0.1f, false);
    }



}
