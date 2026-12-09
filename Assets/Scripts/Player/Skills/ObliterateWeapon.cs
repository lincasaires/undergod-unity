using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ObliterateWeapon : MonoBehaviour
{
    public Transform targetToFollow;
    public float velocity = 1;

    [HideInInspector]
    public Vector2 currentVelocity;
    public float rotateToPlayerDistance = 10f;
    private void FixedUpdate()
    {
        Move();
    }
    public  void Move()
    {
        Vector2 targetPosition = targetToFollow.position;
        Vector2 direction = targetPosition - (Vector2)transform.position;

        float smoothTime = 1f;
        direction = Vector2.SmoothDamp((Vector2)transform.forward, direction.normalized, ref currentVelocity, smoothTime);

        direction.Normalize();
        GetComponent<Rigidbody2D>().velocity = direction * Vector2.Distance(transform.position, targetPosition) * velocity;
        //RotateToPlayer();
        RotateToMouse();
    }
    public void RotateToMouse()
    {

        if (PlayerController.instance.mousePos.x > transform.position.x + rotateToPlayerDistance && transform.rotation.y != 0)
        {
            transform.rotation = Quaternion.Euler(0f, 0f, 0f);
        }
        else if (PlayerController.instance.mousePos.x < transform.position.x - rotateToPlayerDistance && transform.rotation.y == 0)
        {
            transform.rotation = Quaternion.Euler(0f, -180f, 0f);
        }
    }
    public void RotateToPlayer()
    {
        
        if (Game_Manager.instance.player.transform.position.x > transform.position.x + rotateToPlayerDistance && transform.rotation.y != 0)
        {
            transform.rotation = Quaternion.Euler(0f, 0f, 0f);
        }
        else if (Game_Manager.instance.player.transform.position.x < transform.position.x - rotateToPlayerDistance && transform.rotation.y == 0)
        {
            transform.rotation = Quaternion.Euler(0f, -180f, 0f);
        }
    }
}
