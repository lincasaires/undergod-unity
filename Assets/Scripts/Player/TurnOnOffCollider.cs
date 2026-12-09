using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class TurnOnOffCollider : MonoBehaviour
{
    [SerializeField] private Collider2D dealDmgCollider;
    public float delay;
    private float delayCountDown = 0;
    private void OnEnable()
    {
        delayCountDown = 0;
        dealDmgCollider.enabled = true;
    }
  
    private void LateUpdate()
    {
        delayCountDown -= Time.deltaTime;

        dealDmgCollider.enabled = delayCountDown <= 0;

    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        dealDmgCollider.enabled = false;
        delayCountDown = delay;
        if (Game_Manager.instance.GameFps() < 50)
        {
            delayCountDown *= 10;
        }
    }
}
