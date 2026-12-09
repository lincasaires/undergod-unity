using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class GhostTrailEffect : MonoBehaviour
{
    public SpriteRenderer render;
    //public Shader ghostShader;
    public Color color;

    private void Awake()
    {
        //ghostShader = Shader.Find("GUI/Text Shader");
    }

    void ColorSprite()
    {
        //render.material.shader = ghostShader;
        render.color = color;
    }

    public void Finish()
    {
        gameObject.SetActive(false);
    }
    private void Update()
    {
        ColorSprite();
    }
}
