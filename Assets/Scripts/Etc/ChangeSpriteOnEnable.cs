using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ChangeSpriteOnEnable : MonoBehaviour
{
    [SerializeField]private Sprite[] sprites;
    [SerializeField]private SpriteRenderer spriteRenderer;

    private void OnEnable() {
        int randomIndex = Random.Range(0, sprites.Length);
        spriteRenderer.sprite = sprites[randomIndex];
    }
}
