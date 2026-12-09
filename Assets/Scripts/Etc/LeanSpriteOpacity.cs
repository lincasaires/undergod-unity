using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class LeanSpriteOpacity : MonoBehaviour
{
    public GameObject obj; // Referência ao GameObject que contém a imagem que você deseja alterar a opacidade.
    public SpriteRenderer spriteRenderer;
    public LeanTweenType leanType = LeanTweenType.easeInCubic;
    public float fromAlpha = 0;
    public float toAlpha = 1;

    public float leanTime = 1f;

    void Start()
    {
        if (spriteRenderer == null)
        {
            ChangeSpriteOpacity();
            
        }
        else
        {
            ChangeSpriteOpacity(spriteRenderer);
        }
        // Iniciar a função para alterar a opacidade.
    }

    void ChangeSpriteOpacity()
    {
        // Definir a imagem inicialmente com opacidade zero.
        Color corInicial = obj.GetComponent<Renderer>().material.color;
        corInicial.a = fromAlpha;

        // Definir a imagem para ficar completamente opaca.
        Color corFinal = obj.GetComponent<Renderer>().material.color;
        corFinal.a = toAlpha;

        // Usar LeanTween para alterar a opacidade em 1 segundo.
        LeanTween.value(obj, corInicial, corFinal, leanTime)
            .setOnUpdate((Color cor) =>
            {
                obj.GetComponent<Renderer>().material.color = cor;
            }).setEase(leanType);
    }
    void ChangeSpriteOpacity(SpriteRenderer sprite)
    {
        // Definir a imagem inicialmente com opacidade zero.
        Color corInicial = sprite.color; 
        corInicial.a = fromAlpha;

        // Definir a imagem para ficar completamente opaca.
        Color corFinal = sprite.color;
        corFinal.a = toAlpha;

        // Usar LeanTween para alterar a opacidade em 1 segundo.
        LeanTween.value(obj, corInicial, corFinal, leanTime)
            .setOnUpdate((Color cor) =>
            {
                sprite.color = cor;
            }).setEase(leanType);
    }
}
