using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class AutoParallax : MonoBehaviour
{
    Transform cam;
    Vector3 camStartPos;
    public Material mat;
    public float speed;
    public GameObject followObject;
    void Start()
    {
        cam = followObject.transform;//Game_Manager.instance.player.transform;
        camStartPos = cam.position;
    }

    // Update is called once per frame
    void Update()
    {
        float distance = cam.position.x - camStartPos.x;
        mat.SetTextureOffset("_MainTex", new Vector2(distance, distance) * speed);
    }
}
