using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class AutoMoveTexture : MonoBehaviour
{
    public Texture[] textures;
    public float animationSpeed = 1;

    [Range(-0.0066f, 0.1f)]
    public float parallaxSpeed;
    public Transform objToFollow;
    private Vector3 objToFollowStartPos;
    public float speedX = 0;
    public float speedY = 0;



     private Renderer render;

    private void Start()
    {
        // obter o componente Renderer do objeto
        render = GetComponent<Renderer>();
        objToFollowStartPos = objToFollow.position;
        //InvokeRepeating("ChangeSpeedY", 10, 10);
    }
    private void FixedUpdate()
    {
        AnimateTexture();
        //MoveTexture();
    }
    private void Update()
    {
        MoveTexture();
    }

    private float animationCountDown = 10;
    void AnimateTexture()
    {
        animationCountDown -= Time.deltaTime * animationSpeed;
        if(animationCountDown <= 0)
        {
            ChangeTexture();
            animationCountDown = 10;
        }
    }
    private int textureIndex = 0;
    void ChangeTexture()
    {
        render.material.SetTexture("_MainTex", textures[textureIndex]);

        if (textureIndex >= textures.Length-1)
        {
            textureIndex = 0;
        }
        else
        {
            textureIndex++;

        }
    }


    private void MoveTexture()
    {
        Vector2 distance = objToFollow.position - objToFollowStartPos;
        //distance.x *= -1;
        distance.y *= 2;

        Vector2 offset = transform.position;
        offset.x += PlayerManager.instance.rb.velocity.x<0? -speedX * Time.deltaTime/4 : speedX * Time.deltaTime;
        offset.y += speedY * Time.deltaTime;

        distance.x *= parallaxSpeed;
        distance.y *= parallaxSpeed;

        render.material.SetTextureOffset("_MainTex", distance);// * parallaxSpeed);
        transform.position = offset;

        
    }

}
