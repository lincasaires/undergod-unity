using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class HelperWall : MonoBehaviour
{
        Vector2 newPosition = new Vector2(0f,0f);
        void OnCollisionEnter2D(Collision2D collision)
        {
                newPosition.x = transform.position.x;
                newPosition.y = collision.transform.position.y;
                collision.transform.position = newPosition;

        }
}
