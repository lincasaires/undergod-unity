using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ShurikenFollowActivator : MonoBehaviour
{
    public float spinSpeed = 2f;
    public float followSpeed = 2f;


    private void Update()
    {
        transform.rotation = Quaternion.Euler(0, 0, Time.time * spinSpeed);

        transform.position = Vector3.Lerp(transform.position, PlayerController.instance.mousePos, followSpeed * Time.deltaTime);
    }


}
