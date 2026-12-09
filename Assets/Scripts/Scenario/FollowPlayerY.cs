using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class FollowPlayerY : MonoBehaviour
{
    public Transform target; // objeto a ser seguido
    public float speed = 5f; // velocidade de movimento
    public float maxHeight = 2f; // velocidade de movimento
    private float originalPositionY;

    private void Start() {
        originalPositionY = transform.position.y;
    }

    private void LateUpdate()
    {
        if(target.position.y <= originalPositionY*maxHeight)
            ChangePositionY();
    }

    void ChangePositionY(){
        // obter a posição atual do objeto
        Vector3 newPosition = transform.position;

        // atualizar a posição Y do objeto para a posição Y do objeto alvo
        newPosition.y = Mathf.Lerp(transform.position.y, target.position.y + originalPositionY, speed * Time.deltaTime);

        // definir a nova posição do objeto
        transform.position = newPosition;
    }
}
