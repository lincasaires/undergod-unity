using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ParallaxFixed : MonoBehaviour
 {
    Transform cam;
    Vector3 camStartPos;


    public Material mat;

    [Range(-10f, 10f)]
    public float parallaxSpeed;
    public GameObject followObject;
    void Start()
    {
        cam = followObject.transform;//Game_Manager.instance.player.transform;
        camStartPos = cam.position;

    }

    float distance;

    private void Update() {
        distance = cam.position.x - camStartPos.x;
            mat.SetTextureOffset("_MainTex", new Vector2(distance,0)*parallaxSpeed);

        }
    }
 
