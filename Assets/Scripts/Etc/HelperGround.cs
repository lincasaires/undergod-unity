using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class HelperGround : MonoBehaviour
{
    
    void OnCollisionEnter2D(Collision2D collision)
{
    float newPosX = collision.transform.position.x;
    float newPosY = collision.transform.position.y > 50f ? 223f : 1f;
    
    collision.transform.position = new Vector2(newPosX,newPosY);

}
}
