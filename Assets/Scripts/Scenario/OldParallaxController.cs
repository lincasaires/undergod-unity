using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class OldParallaxController : MonoBehaviour
{
    Transform cam;
    Vector3 camStartPos;


    GameObject[] backgrounds;
    Material[] mat;
    float[] backSpeed;
    float farthestBackGround;

    [Range(-0.0066f, 0.1f)]
    public float parallaxSpeed;
    public GameObject followObject;
    void Start()
    {
        cam = followObject.transform;//Game_Manager.instance.player.transform;
        camStartPos = cam.position;
        int backCount = transform.childCount;
        mat = new Material[backCount];
        backSpeed = new float[backCount];
        backgrounds = new GameObject[backCount];

        for(int i = 0; i < backCount; i++){
            backgrounds[i] = transform.GetChild(i).gameObject;
            mat[i] = backgrounds[i].GetComponent<Renderer>().material;
        }
        BackSpeedCalculate(backCount);
    }

    void BackSpeedCalculate(int backCount){
        for (int i =0; i < backCount; i++){// find the farthest bg
            if((backgrounds[i].transform.position.z - cam.position.z) > farthestBackGround){
                farthestBackGround = backgrounds[i].transform.position.z - cam.position.z;
            }
        }

        for (int i = 0; i < backCount;i++){//set the speed of bgs
            backSpeed[i] = 1 - (backgrounds[i].transform.position.z - cam.position.z)/farthestBackGround;
        }
    }

 

    private void Update() {
        
        CastParallax();
    }
    private void CastParallax()
    {
        Vector2 distance = cam.position - camStartPos;
        distance.y *= 2;
        float speed;

        for (int i = 0; i < backgrounds.Length; i++)
        {
            speed = backSpeed[i] * parallaxSpeed;
            mat[i].SetTextureOffset("_MainTex", distance * speed);

            //mat[i].SetTextureOffset("_MainTex", Vector2.Lerp(mat[i].GetTextureOffset("_MainTex"), new Vector2(distance, 0) * speed, Time.deltaTime));


        }

    }
}
